using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.UI.Interfaces;
using DiGi.GIS.PostgreSQL.UI.Windows;
using DiGi.User.Classes;
using DiGi.User.Enums;
using DiGi.User.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    /// <summary>
    /// Sets the limits of the assistants for everybody or for one account, asking for them through <see cref="PostgreSQLUserAssistantLimitsWindow"/> each time the task is started.
    /// <para>The five limits with their defaults and ranges are the list in code; a value outside its range is refused by the window and again by the converter, and every change needs a reason. Each change is logged by the converter with the key, the source, the account id, the old value and the new one (24 §7 rule 6), and a change counts from the next message, because the values are read without a cache.</para>
    /// <para>A cancelled dialog ends the run as canceled and changes nothing.</para>
    /// </summary>
    public class UIPostgreSQLUserAssistantLimitsTask : CancelableBackgroundTask, IGISPostgreSQLUIObject
    {
        private readonly UserPostgreSQLConverter userPostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="UIPostgreSQLUserAssistantLimitsTask"/> class.
        /// </summary>
        /// <param name="userPostgreSQLConverter">The converter addressing the user database.</param>
        public UIPostgreSQLUserAssistantLimitsTask(UserPostgreSQLConverter userPostgreSQLConverter)
        {
            this.userPostgreSQLConverter = userPostgreSQLConverter ?? throw new ArgumentNullException(nameof(userPostgreSQLConverter));
        }

        /// <inheritdoc />
        protected override async Task<bool> ExecuteAsync(CancellationToken token)
        {
            // The dialog is a window, and this runs on a thread pool thread, where a window cannot be created.
            if (System.Windows.Application.Current is not System.Windows.Application application)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "No WPF application is running - the assistant limits cannot be asked for");
                throw new BackgroundTaskFailureException("No WPF application is running - the assistant limits cannot be asked for");
            }

            // Creates what is missing first: a users table that predates the columns fails the reads below.
            if (!await userPostgreSQLConverter.CreateTableAsync(cancellationToken: token) || await userPostgreSQLConverter.GetAssistantAccessesAsync(cancellationToken: token) is not List<KeyValuePair<string, AssistantAccess>> assistantAccesses || assistantAccesses.Count == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The user database could not be created or reached, or holds no account - create a user first");
                throw new BackgroundTaskFailureException("The user database could not be created or reached, or holds no account - create a user first");
            }

            // What the window shows beside each limit: the value stored for everybody and the value stored for
            // the account being edited. Read here, because the dialog must not wait for a database.
            Dictionary<string, List<AssistantSettingResult>> resultsByEmail = [];
            foreach ((string email, AssistantAccess _) in assistantAccesses)
            {
                if (await userPostgreSQLConverter.GetAssistantSettingsAsync(email, cancellationToken: token) is not List<AssistantSettingResult> assistantSettingResults)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The assistant settings of {Email} could not be read - nothing was changed", email);
                    throw new BackgroundTaskFailureException($"The assistant settings of {email} could not be read - nothing was changed");
                }

                resultsByEmail[email] = assistantSettingResults;
            }

            List<(string Key, long? Value)>? values = null;
            AssistantSettingSource source = AssistantSettingSource.Platform;
            string? email_Target = null;
            string? reason = null;

            application.Dispatcher.Invoke(() =>
            {
                PostgreSQLUserAssistantLimitsWindow postgreSQLUserAssistantLimitsWindow = new(assistantAccesses.ConvertAll(x => x.Key), resultsByEmail);
                if (postgreSQLUserAssistantLimitsWindow.ShowDialog() is bool dialogResult && dialogResult && postgreSQLUserAssistantLimitsWindow.TryGetChanges(out List<(string Key, long? Value)>? values_Window, out _))
                {
                    values = values_Window;
                    source = postgreSQLUserAssistantLimitsWindow.Source;
                    email_Target = postgreSQLUserAssistantLimitsWindow.Email;
                    reason = postgreSQLUserAssistantLimitsWindow.Reason;
                }
            });

            if (values is null)
            {
                Serilog.Modify.Log("Setting the assistant limits was cancelled - nothing was changed");
                CancelRun();
                return false;
            }

            return await SetLimitsAsync(source, email_Target, values, reason, token);
        }

        /// <summary>
        /// Asynchronously stores or resets the given assistant limits at one level, and logs one summary line for the run. Each change itself is logged by the converter with the key, the source, the account id, the old value and the new one.
        /// </summary>
        /// <param name="source">Who the values are for: <see cref="AssistantSettingSource.Platform"/> for everybody, or <see cref="AssistantSettingSource.Account"/> for one account.</param>
        /// <param name="email">The email of the account, or null for the value for everybody.</param>
        /// <param name="values">The changed keys with their value, or null for a key whose stored value is taken away.</param>
        /// <param name="reason">The reason for the change; the converter stores and logs it with the row.</param>
        /// <param name="cancellationToken">The token that cancels the run between two values.</param>
        /// <returns>True when every change was stored.</returns>
        /// <exception cref="BackgroundTaskFailureException">Thrown when at least one value could not be stored.</exception>
        public async Task<bool> SetLimitsAsync(AssistantSettingSource source, string? email, List<(string Key, long? Value)>? values, string? reason, CancellationToken cancellationToken)
        {
            int count_Changed = 0;
            int count_Failed = 0;

            foreach ((string key, long? value) in values ?? [])
            {
                // Each value is one statement, so a Stop between two leaves both whole.
                cancellationToken.ThrowIfCancellationRequested();

                AssistantSettingChange assistantSettingChange = value is long value_Set
                    ? await userPostgreSQLConverter.SetAssistantSettingAsync(key, source, email, value_Set, reason, cancellationToken: cancellationToken)
                    : await userPostgreSQLConverter.ResetAssistantSettingAsync(key, source, email, reason, cancellationToken: cancellationToken);

                if (assistantSettingChange is AssistantSettingChange.Done)
                {
                    count_Changed++;
                }
                else
                {
                    count_Failed++;
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The assistant limit {Key} for {Scope} could not be changed - {AssistantSettingChange}", key, source is AssistantSettingSource.Platform ? "everybody" : email ?? "an account", assistantSettingChange);
                }
            }

            if (count_Failed > 0)
            {
                throw new BackgroundTaskFailureException($"{count_Failed} limit(s) could not be changed - see the log");
            }

            Serilog.Modify.Log("Assistant limits set, {Count} value(s) changed for {Scope}", count_Changed, source is AssistantSettingSource.Platform ? "everybody" : email ?? "an account");
            return true;
        }
    }
}

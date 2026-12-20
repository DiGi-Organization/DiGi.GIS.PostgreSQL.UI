using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.UI.Interfaces;
using DiGi.GIS.PostgreSQL.UI.Windows;
using DiGi.User.Enums;
using DiGi.User.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    /// <summary>
    /// Sets which AI models the DiGi assistants may answer each account with, asking for it through <see cref="PostgreSQLUserAssistantAccessWindow"/> each time the task is started.
    /// <para>Every account is Off until it is set here; only an owner starts with every model. Each change is logged with the account, the old value and the new one, and a change counts from the account's next request, because the value is read without a cache.</para>
    /// <para>A cancelled dialog ends the run as canceled and changes nothing.</para>
    /// </summary>
    public class UIPostgreSQLUserAssistantAccessTask : CancelableBackgroundTask, IGISPostgreSQLUIObject
    {
        private readonly UserPostgreSQLConverter userPostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="UIPostgreSQLUserAssistantAccessTask"/> class.
        /// </summary>
        /// <param name="userPostgreSQLConverter">The converter addressing the user database.</param>
        public UIPostgreSQLUserAssistantAccessTask(UserPostgreSQLConverter userPostgreSQLConverter)
        {
            this.userPostgreSQLConverter = userPostgreSQLConverter ?? throw new ArgumentNullException(nameof(userPostgreSQLConverter));
        }

        /// <inheritdoc />
        protected override async Task<bool> ExecuteAsync(CancellationToken token)
        {
            // The dialog is a window, and this runs on a thread pool thread, where a window cannot be created.
            if (System.Windows.Application.Current is not System.Windows.Application application)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "No WPF application is running - the assistant access cannot be asked for");
                throw new BackgroundTaskFailureException("No WPF application is running - the assistant access cannot be asked for");
            }

            // Creates what is missing first: a users table that predates the column fails the read below, and adding
            // the column is also what gives an existing owner every model.
            if (!await userPostgreSQLConverter.CreateTableAsync(cancellationToken: token) || await userPostgreSQLConverter.GetAssistantAccessesAsync(cancellationToken: token) is not List<KeyValuePair<string, AssistantAccess>> assistantAccesses)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The user database could not be created or reached - nothing was changed");
                throw new BackgroundTaskFailureException("The user database could not be created or reached - nothing was changed");
            }

            if (assistantAccesses.Count == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The user database holds no account - create a user first");
                throw new BackgroundTaskFailureException("The user database holds no account - create a user first");
            }

            List<KeyValuePair<string, AssistantAccess>>? changes = null;

            application.Dispatcher.Invoke(() =>
            {
                PostgreSQLUserAssistantAccessWindow postgreSQLUserAssistantAccessWindow = new(assistantAccesses);
                if (postgreSQLUserAssistantAccessWindow.ShowDialog() is bool dialogResult && dialogResult)
                {
                    changes = postgreSQLUserAssistantAccessWindow.Changes;
                }
            });

            if (changes is null)
            {
                Serilog.Modify.Log("Setting the assistant access was cancelled - nothing was changed");
                CancelRun();
                return false;
            }

            return await SetAccessAsync(changes, token);
        }

        /// <summary>
        /// Asynchronously stores the chosen assistant access of each account and logs the run: one line per change with the account, the old value and the new one, and one summary line naming how many accounts still have no value chosen by hand, with their names (23 §8).
        /// <para>A change counts from the account's next request, because the value is read without a cache.</para>
        /// </summary>
        /// <param name="changes">The accounts with the access chosen for them.</param>
        /// <param name="cancellationToken">The token that cancels the run between two accounts.</param>
        /// <returns>True when every change was stored.</returns>
        /// <exception cref="BackgroundTaskFailureException">Thrown when at least one account could not be changed.</exception>
        public async Task<bool> SetAccessAsync(List<KeyValuePair<string, AssistantAccess>>? changes, CancellationToken cancellationToken)
        {
            // The values as they are stored, so the log line of a change names the value it replaces and the
            // summary below can name the accounts still without one.
            Dictionary<string, AssistantAccess> dictionary = [];
            if (await userPostgreSQLConverter.GetAssistantAccessesAsync(cancellationToken: cancellationToken) is List<KeyValuePair<string, AssistantAccess>> assistantAccesses)
            {
                dictionary = new(assistantAccesses);
            }

            int count_Failed = 0;

            foreach ((string email, AssistantAccess assistantAccess) in changes ?? [])
            {
                // Each account is one statement, so a Stop between two leaves both whole.
                cancellationToken.ThrowIfCancellationRequested();

                if (await userPostgreSQLConverter.SetAssistantAccessAsync(email, assistantAccess, cancellationToken: CancellationToken.None))
                {
                    Serilog.Modify.Log("Assistant access of {Email} changed from {AssistantAccess_Old} to {AssistantAccess}", email, dictionary.TryGetValue(email, out AssistantAccess assistantAccess_Old) ? assistantAccess_Old : AssistantAccess.Undefined, assistantAccess);
                }
                else
                {
                    count_Failed++;
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "Assistant access of {Email} could not be changed - the account may have been deleted", email);
                }
            }

            if (count_Failed > 0)
            {
                throw new BackgroundTaskFailureException($"The assistant access of {count_Failed} account(s) could not be changed - see the log");
            }

            // What the owner still has to set by hand before every account has a value (23 §8): the accounts
            // left at Undefined - the ones this run changed have just left the list.
            List<string> emails_WithoutValue = [];
            if (await userPostgreSQLConverter.GetAssistantAccessesAsync(cancellationToken: cancellationToken) is List<KeyValuePair<string, AssistantAccess>> assistantAccesses_After)
            {
                foreach ((string email, AssistantAccess assistantAccess) in assistantAccesses_After)
                {
                    if (assistantAccess is AssistantAccess.Undefined)
                    {
                        emails_WithoutValue.Add(email);
                    }
                }
            }

            Serilog.Modify.Log("Assistant access set, {Count} account(s) changed; {UnsetCount} account(s) still without a value: {UnsetEmails}", changes?.Count ?? 0, emails_WithoutValue.Count, string.Join(", ", emails_WithoutValue));
            return true;
        }
    }
}

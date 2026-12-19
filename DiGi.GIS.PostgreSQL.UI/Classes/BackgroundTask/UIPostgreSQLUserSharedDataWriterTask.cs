using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.UI.Interfaces;
using DiGi.GIS.PostgreSQL.UI.Windows;
using DiGi.User.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    /// <summary>
    /// Sets which accounts may write shared data, asking for it through <see cref="PostgreSQLUserSharedDataWriterWindow"/> each time the task is started.
    /// <para>Every account starts off and the window shows the stored value, so an account that was never set reads as off rather than as a local default. The value is counted at the moment of storing and without a cache: turning an account off stops its very next write, and results stored earlier stay.</para>
    /// <para>Each successful change is logged with the account and the time by the write itself (<c>UserPostgreSQLConverter.SetSharedDataWriterAsync</c>), which this task does not repeat; the line it adds at the end carries only how many accounts changed.</para>
    /// <para>A cancelled dialog ends the run as canceled and changes nothing.</para>
    /// </summary>
    public class UIPostgreSQLUserSharedDataWriterTask : CancelableBackgroundTask, IGISPostgreSQLUIObject
    {
        private readonly UserPostgreSQLConverter userPostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="UIPostgreSQLUserSharedDataWriterTask"/> class.
        /// </summary>
        /// <param name="userPostgreSQLConverter">The converter addressing the user database.</param>
        public UIPostgreSQLUserSharedDataWriterTask(UserPostgreSQLConverter userPostgreSQLConverter)
        {
            this.userPostgreSQLConverter = userPostgreSQLConverter ?? throw new ArgumentNullException(nameof(userPostgreSQLConverter));
        }

        /// <inheritdoc />
        protected override async Task<bool> ExecuteAsync(CancellationToken token)
        {
            // The dialog is a window, and this runs on a thread pool thread, where a window cannot be created.
            if (System.Windows.Application.Current is not System.Windows.Application application)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "No WPF application is running - the shared data writer cannot be asked for");
                throw new BackgroundTaskFailureException("No WPF application is running - the shared data writer cannot be asked for");
            }

            // Creates what is missing first: a users table that predates the column fails the read below, and
            // adding it is also what gives an existing owner the switch at the set-up of DiGi.User.PostgreSQL#3.
            // The listing itself throws rather than answer a value when the database cannot be read, so a failure
            // here reaches the same place as a failure to reach it: nothing is shown and nothing is changed.
            if (!await userPostgreSQLConverter.CreateTableAsync(cancellationToken: token) || await userPostgreSQLConverter.GetSharedDataWritersAsync(cancellationToken: token) is not List<KeyValuePair<string, bool>> sharedDataWriters)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The user database could not be created or reached - nothing was changed");
                throw new BackgroundTaskFailureException("The user database could not be created or reached - nothing was changed");
            }

            if (sharedDataWriters.Count == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The user database holds no account - create a user first");
                throw new BackgroundTaskFailureException("The user database holds no account - create a user first");
            }

            List<KeyValuePair<string, bool>>? changes = null;

            application.Dispatcher.Invoke(() =>
            {
                PostgreSQLUserSharedDataWriterWindow postgreSQLUserSharedDataWriterWindow = new(sharedDataWriters);
                if (postgreSQLUserSharedDataWriterWindow.ShowDialog() is bool dialogResult && dialogResult)
                {
                    changes = postgreSQLUserSharedDataWriterWindow.Changes;
                }
            });

            if (changes is null)
            {
                Serilog.Modify.Log("Setting who may write shared data was cancelled - nothing was changed");
                CancelRun();
                return false;
            }

            int count_Failed = 0;

            // Each account is one statement, so a Stop between two leaves both whole. The write itself logs the
            // account and the time, so no line is added here for a change that went through.
            foreach (KeyValuePair<string, bool> change in changes)
            {
                token.ThrowIfCancellationRequested();

                if (!await userPostgreSQLConverter.SetSharedDataWriterAsync(change.Key, change.Value, cancellationToken: CancellationToken.None))
                {
                    count_Failed++;
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The shared data writer of {Email} could not be changed - the account may have been deleted", change.Key);
                }
            }

            if (count_Failed > 0)
            {
                throw new BackgroundTaskFailureException($"The shared data writer of {count_Failed} account(s) could not be changed - see the log");
            }

            Serilog.Modify.Log("Shared data writer set, {Count} account(s) changed", changes.Count);
            return true;
        }
    }
}

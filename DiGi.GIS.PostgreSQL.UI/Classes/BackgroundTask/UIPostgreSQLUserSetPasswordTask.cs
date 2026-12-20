using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.UI.Interfaces;
using DiGi.GIS.PostgreSQL.UI.Windows;
using DiGi.User.Classes;
using DiGi.User.PostgreSQL.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    // The simple name `User` otherwise resolves to the `DiGi.User` namespace, which every enclosing scope sees
    // before a using directive at the top of the file does - so the type is bound through an alias here, as
    // UserPostgreSQLConverter does in its own file.
    using User = DiGi.User.Classes.User;

    /// <summary>
    /// Replaces the password of an existing account in the user database, asking for it through
    /// <see cref="PostgreSQLUserSetPasswordOptionsWindow"/> each time the task is started. It is the operator-side
    /// half of D69: until e-mail exists, the operator creates accounts and passes passwords on, and without this a
    /// password could never be replaced by the operator.
    /// <para>The password rules are the ones the API applies, from the one function of DiGi.User.PostgreSQL#2
    /// (<c>Query.IsPasswordAcceptable</c>) - this task does not restate them, and neither does the window. The
    /// password reaches the derivation and nothing else: not the row, not the log, and not a field on this task.</para>
    /// <para>The write goes through <c>UserPostgreSQLConverter.ChangePasswordAsync</c>, which stores the password,
    /// moves <c>sessions_valid_from</c> to that moment and ends the account's access tokens - all three in one
    /// transaction - so every session opened before this run is refused by the User, Node and GIS routes, also
    /// after a restart. A running host sees the change within 60 s; no restart of it is needed.</para>
    /// <para>Every refusal - an account that does not exist, a password the rules refuse, a database that cannot be
    /// reached - is thrown as a <see cref="BackgroundTaskFailureException"/> rather than returned, so the task row
    /// carries the reason on hover instead of a bare Failed with the reason buried in the log file. A cancelled
    /// dialog is not a refusal: the run ends as canceled through <see cref="CancelableBackgroundTask"/>, and the
    /// tray logs no error (DiGi-Organization/DiGi.GIS.PostgreSQL.UI#61).</para>
    /// </summary>
    public class UIPostgreSQLUserSetPasswordTask : CancelableBackgroundTask, IGISPostgreSQLUIObject
    {
        private readonly UserPostgreSQLConverter userPostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="UIPostgreSQLUserSetPasswordTask"/> class.
        /// </summary>
        /// <param name="userPostgreSQLConverter">The converter addressing the user database the account lives in.</param>
        public UIPostgreSQLUserSetPasswordTask(UserPostgreSQLConverter userPostgreSQLConverter)
        {
            this.userPostgreSQLConverter = userPostgreSQLConverter ?? throw new ArgumentNullException(nameof(userPostgreSQLConverter));
        }

        /// <inheritdoc />
        protected override async Task<bool> ExecuteAsync(CancellationToken token)
        {
            // The dialog is a window, and this runs on a thread pool thread, where a window cannot be created at
            // all. Without an application there is no user interface thread to move it to.
            if (System.Windows.Application.Current is not System.Windows.Application application)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "No WPF application is running - the new password cannot be asked for");
                throw new BackgroundTaskFailureException("No WPF application is running - the new password cannot be asked for");
            }

            // The accounts are read before the dialog opens, so the operator chooses from the accounts that are
            // there rather than typing an address that may not be.
            List<User>? users = await userPostgreSQLConverter.GetUsersAsync(cancellationToken: token);
            if (users is null || users.Count == 0)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The user database could not be reached or holds no account - no password was set");
                throw new BackgroundTaskFailureException("The user database could not be reached or holds no account - create a user first");
            }

            string? email = null;
            string? password = null;
            bool endAccessTokens = true;

            application.Dispatcher.Invoke(() =>
            {
                PostgreSQLUserSetPasswordOptionsWindow postgreSQLUserSetPasswordOptionsWindow = new([.. users.Select(x => x.Email).OfType<string>()]);

                if (postgreSQLUserSetPasswordOptionsWindow.ShowDialog() is not bool dialogResult || !dialogResult)
                {
                    return;
                }

                email = postgreSQLUserSetPasswordOptionsWindow.Email;
                password = postgreSQLUserSetPasswordOptionsWindow.Password;
                endAccessTokens = postgreSQLUserSetPasswordOptionsWindow.EndAccessTokens;
            });

            // A cancelled dialog leaves these unassigned and ends the run here as canceled, having written nothing -
            // not as a failure, which the tray would log as an error (DiGi-Organization/DiGi.GIS.PostgreSQL.UI#61).
            if (email is null || password is null)
            {
                Serilog.Modify.Log("Setting a password was cancelled - nothing was written");
                CancelRun();
                return false;
            }

            return await SetPasswordAsync(email, password, endAccessTokens, token);
        }

        /// <summary>
        /// Replaces the password of an existing account: applies the password rules, derives the credential and
        /// writes it with <c>UserPostgreSQLConverter.ChangePasswordAsync</c>, which also moves
        /// <c>sessions_valid_from</c> and ends the account's access tokens unless <paramref name="endAccessTokens"/>
        /// is false - the three in one transaction, so a failure leaves all three as they were.
        /// <para>The dialog is deliberately not part of this method: the rules and the write are the whole storage
        /// chain, and they are testable without a window on the thread (DiGi-Organization/DiGi.GIS.PostgreSQL.UI#79).</para>
        /// <para>The success of the write is logged by the write itself, with the account and whether the tokens
        /// ended, so this method adds no second line for the same change.</para>
        /// </summary>
        /// <param name="email">The email of the existing account. This value can be null.</param>
        /// <param name="password">The new password, in plain text. This value can be null.</param>
        /// <param name="endAccessTokens">True to end the account's personal access tokens with the password; false to keep them.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to observe for cancellation requests.</param>
        /// <returns>A task whose result is true when the password was stored.</returns>
        /// <exception cref="BackgroundTaskFailureException">The account does not exist, the password is refused by the rules, or the database could not be reached - nothing was written in any of these.</exception>
        public async Task<bool> SetPasswordAsync(string? email, string? password, bool endAccessTokens, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                throw new BackgroundTaskFailureException("An account and a password are needed to set a password - nothing was written");
            }

            // The whole storage chain first, as the create task does it: CreateTableAsync creates the database when
            // it is absent, then the table, then the credential columns on a table that predates them. All three are
            // idempotent, and the account check below is a read, which finds none of them for itself.
            if (!await userPostgreSQLConverter.CreateTableAsync(cancellationToken: cancellationToken))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The user database could not be created or reached - no password was set for {Email}", email);
                throw new BackgroundTaskFailureException($"The user database could not be created or reached - no password was set for {email}");
            }

            if (await userPostgreSQLConverter.GetUserByEmailAsync(email, cancellationToken: cancellationToken) is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "There is no account with the email {Email} - no password was set", email);
                throw new BackgroundTaskFailureException($"There is no account with the email {email} - no password was set");
            }

            // The rule of 21 §5 point 7 from its one function, so the tray refuses exactly what the API refuses:
            // 12 to 128 characters, no composition rule, not containing the address, not a common password. The
            // window does not restate any of it, so there is one place that decides.
            if (!DiGi.User.PostgreSQL.Query.IsPasswordAcceptable(password, email))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "The password offered for {Email} is refused by the password rules - no password was set", email);
                throw new BackgroundTaskFailureException($"The password is refused by the password rules (at least 12 and at most 128 characters, not containing the address, not one of the common passwords) - no password was set for {email}");
            }

            UserCredential? userCredential = DiGi.User.PostgreSQL.Create.UserCredential(email, password);
            if (userCredential is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "A password credential could not be derived for {Email} - no password was set", email);
                throw new BackgroundTaskFailureException($"A password credential could not be derived for {email} - no password was set");
            }

            // The write logs the change itself, with the account and whether the tokens ended, so there is no
            // second line here for the same change.
            if (!await userPostgreSQLConverter.ChangePasswordAsync(userCredential, endAccessTokens, cancellationToken: cancellationToken))
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The password of {Email} could not be set", email);
                throw new BackgroundTaskFailureException($"The password of {email} could not be set - no password was changed");
            }

            return true;
        }
    }
}

using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace DiGi.GIS.PostgreSQL.UI.Windows
{
    /// <summary>
    /// Interaction logic for PostgreSQLUserSetPasswordOptionsWindow.xaml
    /// <para>Asks for the account whose password is replaced, the new password twice, and whether the account's
    /// access tokens end with it - ticked, because that is what setting a password does unless the operator
    /// unticks it (21 §5 point 6).</para>
    /// <para>It does not repeat the password rules: the rule lives in one function
    /// (<c>Query.IsPasswordAcceptable</c> of DiGi.User.PostgreSQL#2) and the task applies it, so this window only
    /// collects what was typed. No account is preselected: the operator chooses the one whose password is replaced,
    /// so an OK given without looking cannot fall on whichever account happens to be first. Like the create window it carries no options object - the password would outlive
    /// the dialog on the task for the life of the process.</para>
    /// </summary>
    public partial class PostgreSQLUserSetPasswordOptionsWindow : Window
    {
        private string? email;
        private string? password;
        private bool endAccessTokens = true;

        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLUserSetPasswordOptionsWindow"/> class.
        /// </summary>
        /// <param name="emails">The addresses of the existing accounts, in the order they are offered.</param>
        public PostgreSQLUserSetPasswordOptionsWindow(IEnumerable<string>? emails)
        {
            InitializeComponent();

            SetAccounts(emails);
        }

        /// <summary>
        /// Gets the email of the account chosen. Meaningful only after the dialog was closed with OK.
        /// </summary>
        public string? Email => email;

        /// <summary>
        /// Gets whether the account's access tokens were ended with the password. Meaningful only after the dialog
        /// was closed with OK; the window opens with it ticked.
        /// </summary>
        public bool EndAccessTokens => endAccessTokens;

        /// <summary>
        /// Gets the plain text password typed. It exists only between the dialog being closed with OK and the
        /// credential being derived, and is never written to the database or to a log.
        /// </summary>
        public string? Password => password;

        private void Button_Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Button_OK_Click(object sender, RoutedEventArgs e)
        {
            // A combo box holds one selection or none, so nothing here has to reject a second one.
            if (ComboBox_Account.SelectedItem is not ComboBoxItem comboBoxItem || comboBoxItem.Tag is not string email_Value)
            {
                MessageBox.Show("An account has to be selected.", Title ?? string.Empty, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string password_Value = PasswordBox_Password.Password;
            if (string.IsNullOrEmpty(password_Value))
            {
                MessageBox.Show("A password has to be given.", Title ?? string.Empty, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Ordinal, and not trimmed: a password is compared exactly as it was typed, so a difference in case or
            // in surrounding space is a difference.
            if (!string.Equals(password_Value, PasswordBox_PasswordRepeat.Password, System.StringComparison.Ordinal))
            {
                MessageBox.Show("The two passwords do not match.", Title ?? string.Empty, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            email = email_Value;
            password = password_Value;
            endAccessTokens = CheckBox_EndAccessTokens.IsChecked == true;

            DialogResult = true;
            Close();
        }

        private void SetAccounts(IEnumerable<string>? emails)
        {
            if (emails is null)
            {
                return;
            }

            foreach (string email_Item in emails)
            {
                if (string.IsNullOrWhiteSpace(email_Item))
                {
                    continue;
                }

                // The value travels in the Tag: the item shows what an operator reads, and parsing the text back
                // would tie the selection to the wording of a caption.
                ComboBoxItem comboBoxItem = new()
                {
                    Content = email_Item,
                    Tag = email_Item
                };

                ComboBox_Account.Items.Add(comboBoxItem);
            }
        }
    }
}

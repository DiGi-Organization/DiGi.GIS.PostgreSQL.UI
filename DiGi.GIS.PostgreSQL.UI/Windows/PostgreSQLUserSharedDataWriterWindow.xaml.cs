using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace DiGi.GIS.PostgreSQL.UI.Windows
{
    /// <summary>
    /// Interaction logic for PostgreSQLUserSharedDataWriterWindow.xaml
    /// <para>Shows every account with whether it may write shared data, and lets the operator change it. It writes nothing itself: the task that opened it reads <see cref="Changes"/> after OK.</para>
    /// <para>The value it shows is the one stored in the database, read when the task started - there is no local default to fall back on, so an account that was never set shows as off rather than as something the window made up.</para>
    /// <para>It has no Import and Export of settings: the values belong to the accounts of one database, not to a run that could be repeated elsewhere.</para>
    /// </summary>
    public partial class PostgreSQLUserSharedDataWriterWindow : Window
    {
        private readonly List<(string Email, bool SharedDataWriter, CheckBox CheckBox)> rows = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLUserSharedDataWriterWindow"/> class.
        /// </summary>
        /// <param name="sharedDataWriters">The emails of the accounts with whether each may write shared data, in the order they are shown.</param>
        public PostgreSQLUserSharedDataWriterWindow(IEnumerable<KeyValuePair<string, bool>>? sharedDataWriters)
        {
            InitializeComponent();

            SetUsers(sharedDataWriters);
        }

        /// <summary>
        /// Gets the accounts whose switch differs from the value they were shown with, with the selected value. Meaningful only after the dialog was closed with OK.
        /// </summary>
        public List<KeyValuePair<string, bool>> Changes
        {
            get
            {
                List<KeyValuePair<string, bool>> result = [];
                foreach ((string email, bool sharedDataWriter, CheckBox checkBox) in rows)
                {
                    bool value = checkBox.IsChecked == true;
                    if (value != sharedDataWriter)
                    {
                        result.Add(new KeyValuePair<string, bool>(email, value));
                    }
                }

                return result;
            }
        }

        private void Button_Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Button_OK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void SetUsers(IEnumerable<KeyValuePair<string, bool>>? sharedDataWriters)
        {
            if (sharedDataWriters is null)
            {
                return;
            }

            foreach ((string email, bool sharedDataWriter) in sharedDataWriters)
            {
                CheckBox checkBox = new()
                {
                    Content = "May write shared data",
                    IsChecked = sharedDataWriter,
                    Width = 180,
                    Height = 23,
                    VerticalAlignment = VerticalAlignment.Center
                };

                AutomationProperties.SetName(checkBox, email);

                // The tooltip says what the box holds for this account, which the repeated caption cannot: the
                // address is trimmed to fit and the box itself shows only the switch.
                checkBox.ToolTip = $"{email}: {(sharedDataWriter ? "on" : "off")}";

                // The tooltip holds the whole address, which a long one loses to the trimming.
                TextBlock textBlock = new()
                {
                    Text = email,
                    ToolTip = email,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 10, 0)
                };

                DockPanel dockPanel = new() { Margin = new Thickness(0, 3, 5, 3) };
                DockPanel.SetDock(checkBox, Dock.Right);
                dockPanel.Children.Add(checkBox);
                dockPanel.Children.Add(textBlock);

                StackPanel_Users.Children.Add(dockPanel);
                rows.Add((email, sharedDataWriter, checkBox));
            }
        }
    }
}

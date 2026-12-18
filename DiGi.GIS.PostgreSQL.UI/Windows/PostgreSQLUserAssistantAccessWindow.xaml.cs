using DiGi.Core;
using DiGi.User.Enums;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace DiGi.GIS.PostgreSQL.UI.Windows
{
    /// <summary>
    /// Interaction logic for PostgreSQLUserAssistantAccessWindow.xaml
    /// <para>Shows every account with the AI models the assistants may answer it with, and lets the operator change them. It writes nothing itself: the task that opened it reads <see cref="Changes"/> after OK.</para>
    /// <para>It has no Import and Export of settings: the values belong to the accounts of one database, not to a run that could be repeated elsewhere.</para>
    /// </summary>
    public partial class PostgreSQLUserAssistantAccessWindow : Window
    {
        private readonly List<(string Email, AssistantAccess AssistantAccess, ComboBox ComboBox)> rows = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLUserAssistantAccessWindow"/> class.
        /// </summary>
        /// <param name="assistantAccesses">The emails of the accounts with their present access, in the order they are shown.</param>
        public PostgreSQLUserAssistantAccessWindow(IEnumerable<KeyValuePair<string, AssistantAccess>>? assistantAccesses)
        {
            InitializeComponent();

            SetUsers(assistantAccesses);
        }

        /// <summary>
        /// Gets the accounts whose selection differs from the access they were shown with, with the selected access. Meaningful only after the dialog was closed with OK.
        /// </summary>
        public List<KeyValuePair<string, AssistantAccess>> Changes
        {
            get
            {
                List<KeyValuePair<string, AssistantAccess>> result = [];
                foreach ((string email, AssistantAccess assistantAccess, ComboBox comboBox) in rows)
                {
                    if (comboBox.SelectedItem is ComboBoxItem comboBoxItem && comboBoxItem.Tag is AssistantAccess assistantAccess_Selected && assistantAccess_Selected != assistantAccess)
                    {
                        result.Add(new KeyValuePair<string, AssistantAccess>(email, assistantAccess_Selected));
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

        private void SetUsers(IEnumerable<KeyValuePair<string, AssistantAccess>>? assistantAccesses)
        {
            if (assistantAccesses is null)
            {
                return;
            }

            foreach ((string email, AssistantAccess assistantAccess) in assistantAccesses)
            {
                ComboBox comboBox = new() { Width = 180, Height = 23 };
                AutomationProperties.SetName(comboBox, email);

                foreach (AssistantAccess assistantAccess_Item in new AssistantAccess[] { AssistantAccess.Off, AssistantAccess.OwnModels, AssistantAccess.AllModels })
                {
                    // The value travels in the Tag; the item shows the description the operator reads.
                    ComboBoxItem comboBoxItem = new()
                    {
                        Content = assistantAccess_Item.Description() ?? assistantAccess_Item.ToString(),
                        Tag = assistantAccess_Item
                    };

                    comboBox.Items.Add(comboBoxItem);

                    if (assistantAccess_Item == assistantAccess)
                    {
                        comboBox.SelectedItem = comboBoxItem;
                    }
                }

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
                DockPanel.SetDock(comboBox, Dock.Right);
                dockPanel.Children.Add(comboBox);
                dockPanel.Children.Add(textBlock);

                StackPanel_Users.Children.Add(dockPanel);
                rows.Add((email, assistantAccess, comboBox));
            }
        }
    }
}

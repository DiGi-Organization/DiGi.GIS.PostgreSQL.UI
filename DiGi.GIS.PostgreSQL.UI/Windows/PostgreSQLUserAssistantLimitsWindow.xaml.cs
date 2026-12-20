using DiGi.User.Classes;
using DiGi.User.Enums;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace DiGi.GIS.PostgreSQL.UI.Windows
{
    /// <summary>
    /// Interaction logic for PostgreSQLUserAssistantLimitsWindow.xaml
    /// <para>Shows the five assistant limits with their defaults and ranges, and lets the operator set or reset the value for everybody or the value for one account. A value outside its range is refused with the range named, a text that is not a number is refused, and every change needs a reason (24 §6). It writes nothing itself: the task that opened it reads <see cref="TryGetChanges"/> after OK.</para>
    /// <para>It has no Import and Export of settings: the values belong to the limits of one database, not to a run that could be repeated elsewhere.</para>
    /// </summary>
    public partial class PostgreSQLUserAssistantLimitsWindow : Window
    {
        private readonly List<(string Key, long Minimum, long Maximum, long DefaultValue, TextBox TextBox, CheckBox CheckBox_Reset)> rows = [];
        private readonly IDictionary<string, List<AssistantSettingResult>>? resultsByEmail;
        private bool loaded;

        /// <summary>
        /// Initializes a new instance of the <see cref="PostgreSQLUserAssistantLimitsWindow"/> class.
        /// </summary>
        /// <param name="emails">The emails of the accounts the operator may set one account's value for, in the order they are offered.</param>
        /// <param name="resultsByEmail">The assistant setting results of each account, which hold the value stored for everybody and the one stored for that account.</param>
        public PostgreSQLUserAssistantLimitsWindow(IEnumerable<string>? emails, IDictionary<string, List<AssistantSettingResult>>? resultsByEmail)
        {
            InitializeComponent();

            this.resultsByEmail = resultsByEmail;

            foreach (string email in emails ?? [])
            {
                ComboBox_Accounts.Items.Add(email);
            }

            if (ComboBox_Accounts.Items.Count > 0)
            {
                ComboBox_Accounts.SelectedIndex = 0;
            }

            SetLimits();

            // The Checked of the preselected radio fires while the window is still being built, long before
            // the rows exist; the handlers stay closed until this point.
            loaded = true;
        }

        /// <summary>
        /// Gets who the changed values are for: <see cref="AssistantSettingSource.Platform"/> for everybody, or <see cref="AssistantSettingSource.Account"/> for the account chosen above.
        /// </summary>
        public AssistantSettingSource Source => RadioButton_Account.IsChecked == true && ComboBox_Accounts.SelectedItem is string ? AssistantSettingSource.Account : AssistantSettingSource.Platform;

        /// <summary>
        /// Gets the email of the account chosen above, or null when the values are for everybody.
        /// </summary>
        public string? Email => Source is AssistantSettingSource.Account ? ComboBox_Accounts.SelectedItem as string : null;

        /// <summary>
        /// Gets the reason typed for the change. Every change needs one.
        /// </summary>
        public string? Reason => TextBox_Reason.Text;

        /// <summary>
        /// Reads the changed limits: the value the operator typed for a row, or null for a row whose "Reset to default" is ticked. Refuses what cannot be stored as typed - a value outside its range, with the range named, a text that is not a number, and a change with no reason - and leaves the caller nothing to write.
        /// </summary>
        /// <param name="values">The changed keys with their value, or null when something was refused.</param>
        /// <param name="refusal">Why nothing was written, or null when the values are ready.</param>
        /// <returns>True when the changed values may be written; otherwise, false.</returns>
        public bool TryGetChanges(out List<(string Key, long? Value)>? values, out string? refusal)
        {
            values = null;
            refusal = null;

            List<(string Key, long? Value)> changes = [];
            foreach ((string key, long minimum, long maximum, long _, TextBox textBox, CheckBox checkBox_Reset) in rows)
            {
                if (checkBox_Reset.IsChecked == true)
                {
                    changes.Add((key, null));
                    continue;
                }

                string text = textBox.Text.Trim();
                if (text.Length == 0)
                {
                    continue;
                }

                if (!long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out long value))
                {
                    refusal = $"{key}: '{text}' is not a number.";
                    return false;
                }

                if (value < minimum || value > maximum)
                {
                    refusal = $"{key}: {value} is outside its range {minimum} to {maximum}.";
                    return false;
                }

                changes.Add((key, value));
            }

            if (changes.Count > 0 && string.IsNullOrWhiteSpace(TextBox_Reason.Text))
            {
                refusal = "Every change needs a reason.";
                return false;
            }

            values = changes;
            return true;
        }

        private void Accounts_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (!loaded)
            {
                return;
            }

            SetLimits();
        }

        private void Button_Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void Button_OK_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetChanges(out _, out string? refusal))
            {
                TextBlock_Refusal.Text = refusal ?? string.Empty;
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CheckBox_Reset_Changed(object sender, RoutedEventArgs e)
        {
            // A row that resets writes no value, so its value field is closed while the box is ticked.
            foreach ((string _, long _, long _, long _, TextBox textBox, CheckBox checkBox_Reset) in rows)
            {
                if (ReferenceEquals(checkBox_Reset, sender))
                {
                    textBox.IsEnabled = checkBox_Reset.IsChecked != true;
                }
            }
        }

        private void Scope_Changed(object sender, RoutedEventArgs e)
        {
            if (!loaded)
            {
                return;
            }

            SetLimits();
        }

        private void SetLimits()
        {
            if (rows.Count == 0)
            {
                foreach (AssistantSettingDefinition assistantSettingDefinition in User.Create.AssistantSettingDefinitions())
                {
                    string key = assistantSettingDefinition.Key ?? string.Empty;
                    long minimum = assistantSettingDefinition.Minimum;
                    long maximum = assistantSettingDefinition.Maximum;
                    long defaultValue = assistantSettingDefinition.DefaultValue;

                    TextBox textBox = new() { Width = 90, Height = 23 };
                    AutomationProperties.SetName(textBox, key);
                    textBox.TextChanged += TextBox_TextChanged;

                    CheckBox checkBox_Reset = new() { Content = "Reset to default", Width = 120, VerticalAlignment = VerticalAlignment.Center };
                    AutomationProperties.SetName(checkBox_Reset, $"{key} reset");
                    checkBox_Reset.Checked += CheckBox_Reset_Changed;
                    checkBox_Reset.Unchecked += CheckBox_Reset_Changed;

                    // The default and the range travel with the row, so the operator reads them beside the
                    // value and the refusal can name the range without a second lookup.
                    TextBlock textBlock = new()
                    {
                        Text = $"{key} - default {defaultValue.ToString(CultureInfo.InvariantCulture)}, range {minimum.ToString(CultureInfo.InvariantCulture)} to {maximum.ToString(CultureInfo.InvariantCulture)}",
                        ToolTip = key,
                        TextTrimming = TextTrimming.CharacterEllipsis,
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(0, 0, 10, 0)
                    };

                    DockPanel dockPanel = new() { Margin = new Thickness(0, 3, 5, 3) };
                    DockPanel.SetDock(checkBox_Reset, Dock.Right);
                    DockPanel.SetDock(textBox, Dock.Right);
                    dockPanel.Children.Add(checkBox_Reset);
                    dockPanel.Children.Add(textBox);
                    dockPanel.Children.Add(textBlock);

                    StackPanel_Limits.Children.Add(dockPanel);
                    rows.Add((key, minimum, maximum, defaultValue, textBox, checkBox_Reset));
                }
            }

            foreach ((string key, long _, long _, long _, TextBox textBox, CheckBox checkBox_Reset) in rows)
            {
                // The value stored at the level being edited, or an empty field when there is none.
                long? value = StoredValue(key);
                textBox.Text = value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
                checkBox_Reset.IsChecked = false;
                textBox.IsEnabled = true;
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            TextBlock_Refusal.Text = string.Empty;
        }

        private List<AssistantSettingResult>? Results()
        {
            if (resultsByEmail is null)
            {
                return null;
            }

            if (Source is AssistantSettingSource.Account && Email is string email && resultsByEmail.TryGetValue(email, out List<AssistantSettingResult>? results_Account))
            {
                return results_Account;
            }

            // The value for everybody is the same for every account, so any account's results carry it.
            foreach (List<AssistantSettingResult> results in resultsByEmail.Values)
            {
                return results;
            }

            return null;
        }

        private long? StoredValue(string key)
        {
            List<AssistantSettingResult>? results = Results();
            if (results is null)
            {
                return null;
            }

            foreach (AssistantSettingResult assistantSettingResult in results)
            {
                if (string.Equals(assistantSettingResult.Key, key, System.StringComparison.Ordinal))
                {
                    return Source is AssistantSettingSource.Account ? assistantSettingResult.AccountValue : assistantSettingResult.PlatformValue;
                }
            }

            return null;
        }
    }
}

using DiGi.Core.Interfaces;
using DiGi.GIS.PostgreSQL.UI.Classes;
using DiGi.GIS.PostgreSQL.UI.Windows;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace DiGi.GIS.PostgreSQL.UI.Controls
{
    /// <summary>
    /// The "DiGi Node" page of the tray (DiGi.GIS.PostgreSQL.UI#81, DiGi.Node D92): machines, jobs, alarms, packages and settings of the node service, and the actions of the operator.
    /// <para>Everything is read and done through the <c>node/admin/</c> routes; the page never opens a database. Every action asks for a reason behind a confirmation.</para>
    /// </summary>
    public partial class NodeAdminControl : UserControl
    {
        private HttpClient? httpClient;

        private bool isBusy;

        private bool isRead;

        private List<NodeAdminNode>? nodeAdminNodes;

        private List<NodeAdminJob>? nodeAdminJobs;

        private List<NodeAdminWorkflow>? nodeAdminWorkflows;

        private List<NodeAdminPackage>? nodeAdminPackages;

        // The account whose values the Settings list shows: an action never applies to what is only typed.
        private int? userId_Settings;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminControl"/> class. Nothing is read until <see cref="SetHttpClient"/> gave it a client.
        /// </summary>
        public NodeAdminControl()
        {
            InitializeComponent();

            ComboBox_State.Items.Add(new ComboBoxItem() { Content = "All states" });
            foreach (NodeJobStatus nodeJobStatus in Enum.GetValues<NodeJobStatus>().Where(x => x != NodeJobStatus.Undefined))
            {
                ComboBox_State.Items.Add(new ComboBoxItem() { Content = Query.NodeAdminText(nodeJobStatus), Tag = nodeJobStatus });
            }

            ComboBox_State.SelectedIndex = 0;

            SetNodeFilter();
        }

        /// <summary>
        /// Gets or sets the question for a reason: it takes the title and what will happen, and returns the reason, or null when the operator gave up. Null asks in <see cref="NodeAdminReasonWindow"/>.
        /// </summary>
        public Func<string, string, string?>? ReasonPrompt { get; set; }

        /// <summary>
        /// Gets the answer whether a read or an action is under way.
        /// </summary>
        public bool IsBusy => isBusy;

        /// <summary>
        /// Sets the client of the operator routes.
        /// </summary>
        /// <param name="httpClient">The client of <see cref="Create.HttpClient_NodeAdmin"/>, or null when the connection is not set up.</param>
        public void SetHttpClient(HttpClient? httpClient)
        {
            this.httpClient = httpClient;
            isRead = false;

            TextBlock_Server.Text = httpClient?.BaseAddress is Uri uri ? $"Server: {uri}" : "Not connected.";
            if (httpClient is null)
            {
                TextBlock_Status.Text = $"Not set up: put Url and Key, the operator key of the server, in {Constants.FileName.NodeWebAPIClientConfigurationFile} beside the application and start it again.";
            }
        }

        /// <summary>
        /// Reads every list again.
        /// </summary>
        /// <param name="message">What to say first, such as the result of an action.</param>
        /// <returns>The task.</returns>
        public async Task RefreshAsync(string? message = null)
        {
            if (isBusy || httpClient is null)
            {
                return;
            }

            isRead = true;

            int? userId = Query.NodeAdminUserId(ComboBox_Account.Text);
            if (userId is null && !string.IsNullOrWhiteSpace(ComboBox_Account.Text))
            {
                TextBlock_Status.Text = "The account is a number, or one of the list.";
                return;
            }

            NodeJobStatus? nodeJobStatus = (ComboBox_State.SelectedItem as ComboBoxItem)?.Tag is NodeJobStatus nodeJobStatus_Temp ? nodeJobStatus_Temp : null;
            Guid? nodeId = (ComboBox_Node.SelectedItem as ComboBoxItem)?.Tag is Guid guid ? guid : null;
            if (!int.TryParse(TextBox_Take.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int take) || take < 1)
            {
                take = 100;
                TextBox_Take.Text = "100";
            }

            SetBusy(true);
            try
            {
                Task<NodeAdminResponse> task_Nodes = httpClient.NodeAdminGetAsync(Constants.NodeAdminUri.Nodes);
                Task<NodeAdminResponse> task_Jobs = httpClient.NodeAdminGetAsync(Query.NodeAdminRequestUri(nodeJobStatus, nodeId, take));
                Task<NodeAdminResponse> task_Alarms = httpClient.NodeAdminGetAsync(Constants.NodeAdminUri.Alarms);
                Task<NodeAdminResponse> task_Packages = httpClient.NodeAdminGetAsync(Constants.NodeAdminUri.Packages);
                Task<NodeAdminResponse> task_Settings = httpClient.NodeAdminGetAsync(Query.NodeAdminRequestUri(userId));

                await Task.WhenAll(task_Nodes, task_Jobs, task_Alarms, task_Packages, task_Settings);

                List<(string View, string Message)> failures = [];

                nodeAdminNodes = Read<NodeAdminNodesResult>("Machines", task_Nodes.Result, failures)?.NodeAdminNodes;
                NodeAdminJobsResult? nodeAdminJobsResult = Read<NodeAdminJobsResult>("Jobs", task_Jobs.Result, failures);
                nodeAdminJobs = nodeAdminJobsResult?.NodeAdminJobs;
                nodeAdminWorkflows = nodeAdminJobsResult?.NodeAdminWorkflows;
                nodeAdminPackages = Read<NodeAdminPackagesResult>("Packages", task_Packages.Result, failures)?.NodeAdminPackages;

                SetItems(DataGrid_Nodes, nodeAdminNodes, x => x.Id);
                DataGrid_Jobs.ItemsSource = nodeAdminJobs;
                DataGrid_Workflows.ItemsSource = nodeAdminWorkflows;
                DataGrid_Alarms.ItemsSource = Read<NodeAlarmsResult>("Alarms", task_Alarms.Result, failures)?.NodeAlarms;
                SetItems(DataGrid_Packages, nodeAdminPackages, x => x.Id);

                List<NodeAdminSettingRow>? nodeAdminSettingRows = Create.NodeAdminSettingRows(Read<NodeSettingsResult>("Settings", task_Settings.Result, failures));
                userId_Settings = nodeAdminSettingRows is null ? null : userId;
                SetItems(DataGrid_Settings, nodeAdminSettingRows, x => x.Key);
                TextBlock_Account.Text = userId_Settings is int userId_Temp ? $"Shown: account #{userId_Temp.ToString(CultureInfo.InvariantCulture)}" : "Shown: everybody";

                // A list that was not read says nothing about who exists, so the filters keep what they had.
                if (nodeAdminNodes is not null)
                {
                    SetNodeFilter();
                }

                SetAccounts();

                string read = failures.Count == 0
                    ? $"Read at {DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture)}."
                    : string.Join(" ", failures.GroupBy(x => x.Message).Select(x => $"{string.Join(", ", x.Select(y => y.View))}: {x.Key}"));

                TextBlock_Status.Text = string.IsNullOrWhiteSpace(message) ? read : $"{message} {read}";
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static T? Read<T>(string view, NodeAdminResponse nodeAdminResponse, List<(string View, string Message)> failures) where T : class, ISerializableObject
        {
            if (!nodeAdminResponse.Succeeded)
            {
                failures.Add((view, nodeAdminResponse.Message ?? "Not read."));
                return null;
            }

            T? result = Query.NodeAdminResult<T>(nodeAdminResponse.Json);
            if (result is null)
            {
                failures.Add((view, "The answer of the server could not be read."));
            }

            return result;
        }

        private static void SetItems<T, TKey>(DataGrid dataGrid, List<T>? items, Func<T, TKey> key) where T : class
        {
            T? item_Selected = dataGrid.SelectedItem as T;

            dataGrid.ItemsSource = items;

            if (item_Selected is not null)
            {
                dataGrid.SelectedItem = items?.FirstOrDefault(x => Equals(key(x), key(item_Selected)));
            }
        }

        private void SetNodeFilter()
        {
            Guid? nodeId = (ComboBox_Node.SelectedItem as ComboBoxItem)?.Tag is Guid guid ? guid : null;

            ComboBox_Node.Items.Clear();
            ComboBox_Node.Items.Add(new ComboBoxItem() { Content = "All machines" });
            foreach (NodeAdminNode nodeAdminNode in nodeAdminNodes ?? [])
            {
                ComboBox_Node.Items.Add(new ComboBoxItem() { Content = nodeAdminNode.Name, Tag = nodeAdminNode.Id });
            }

            ComboBox_Node.SelectedItem = ComboBox_Node.Items.OfType<ComboBoxItem>().FirstOrDefault(x => x.Tag is Guid guid_Temp && guid_Temp == nodeId) ?? ComboBox_Node.Items[0];
        }

        private void SetAccounts()
        {
            string text = ComboBox_Account.Text;

            ComboBox_Account.ItemsSource = Query.NodeAdminUsers(nodeAdminNodes, nodeAdminJobs, nodeAdminWorkflows, nodeAdminPackages).Select(x => Query.NodeAdminText(x)).ToList();
            ComboBox_Account.Text = text;
        }

        private void SetBusy(bool isBusy_New)
        {
            isBusy = isBusy_New;
            ProgressBar_Busy.Visibility = isBusy_New ? Visibility.Visible : Visibility.Collapsed;
        }

        private string? PromptReason(string title, string message)
        {
            NodeAdminReasonWindow nodeAdminReasonWindow = new(title, message)
            {
                Owner = Window.GetWindow(this)
            };

            return nodeAdminReasonWindow.ShowDialog() == true ? nodeAdminReasonWindow.Reason : null;
        }

        private async Task ActAsync(string title, string message, string requestUri, Func<string, ISerializableObject> body, Func<string?, string> done)
        {
            if (httpClient is null)
            {
                return;
            }

            // Said, not ignored: an operator who presses "Stop now" must know that nothing was sent.
            if (isBusy)
            {
                TextBlock_Status.Text = $"{title} was not sent: the page is still waiting for the server. Try again.";
                return;
            }

            string? reason = (ReasonPrompt ?? PromptReason)(title, message)?.Trim();
            if (string.IsNullOrEmpty(reason))
            {
                return;
            }

            NodeAdminResponse nodeAdminResponse;

            SetBusy(true);
            try
            {
                nodeAdminResponse = await httpClient.NodeAdminPostAsync(requestUri, body(reason));
            }
            finally
            {
                SetBusy(false);
            }

            // Also after a failure: an answer that never came does not say that nothing happened.
            await RefreshAsync(nodeAdminResponse.Succeeded ? done(nodeAdminResponse.Json) : $"{title} failed: {nodeAdminResponse.Message}");
        }

        private static string Counts(string title, string? json)
        {
            NodeAdminActionResult? nodeAdminActionResult = Query.NodeAdminResult<NodeAdminActionResult>(json);

            return nodeAdminActionResult is null
                ? $"{title}: done."
                : $"{title}: done, {nodeAdminActionResult.NodeCount.ToString(CultureInfo.InvariantCulture)} machine(s), {nodeAdminActionResult.JobCount.ToString(CultureInfo.InvariantCulture)} job(s).";
        }

        private async Task SetSettingAsync(bool isAccount, bool isReset)
        {
            if (DataGrid_Settings.SelectedItem is not NodeAdminSettingRow nodeAdminSettingRow || (isAccount && userId_Settings is null))
            {
                return;
            }

            long? value = null;
            if (!isReset)
            {
                if (!long.TryParse(TextBox_Value.Text.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long value_Temp))
                {
                    TextBlock_Status.Text = "Enter a whole number.";
                    return;
                }

                value = value_Temp;
            }

            int? userId = isAccount ? userId_Settings : null;
            string target = userId is int userId_Temp ? $"account #{userId_Temp.ToString(CultureInfo.InvariantCulture)}" : "everybody";
            string title = isReset ? $"Reset {nodeAdminSettingRow.Key}" : $"Set {nodeAdminSettingRow.Key}";
            string change = value is long value_Text ? $"New value: {value_Text.ToString(CultureInfo.InvariantCulture)}" : "The stored value is removed";

            await ActAsync(
                title,
                $"{nodeAdminSettingRow.Description}\n{change}, for {target}. Range: {nodeAdminSettingRow.Range}.",
                Constants.NodeAdminUri.Settings,
                x => new NodeAdminSettingRequest(nodeAdminSettingRow.Key, userId, value, x),
                x => $"{title} for {target}: done.");
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            // Read once, when the page is first shown; after that the operator refreshes.
            if (!isRead)
            {
                await RefreshAsync();
            }
        }

        private async void Button_Refresh_Click(object sender, RoutedEventArgs e)
        {
            await RefreshAsync();
        }

        private void DataGrid_Nodes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            NodeAdminNode? nodeAdminNode = DataGrid_Nodes.SelectedItem as NodeAdminNode;

            TextBox_Evidence.Text = Query.NodeAdminText_Json(nodeAdminNode?.DisputeEvidenceJson);
            ComboBox_Owners.ItemsSource = nodeAdminNode?.Owners?.Select(x => new ComboBoxItem() { Content = Query.NodeAdminText(x), Tag = x.UserId }).ToList();
            ComboBox_Owners.SelectedIndex = nodeAdminNode?.Owners is { Count: > 0 } ? 0 : -1;

            Button_ClearDispute.IsEnabled = nodeAdminNode?.DisputedAt is not null;
            Button_Disconnect.IsEnabled = ComboBox_Owners.SelectedIndex >= 0;
        }

        private void DataGrid_Packages_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Button_Withdraw.IsEnabled = DataGrid_Packages.SelectedItem is NodeAdminPackage;
            Button_Stop_Package.IsEnabled = DataGrid_Packages.SelectedItem is NodeAdminPackage;
        }

        private void DataGrid_Settings_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            NodeAdminSettingRow? nodeAdminSettingRow = DataGrid_Settings.SelectedItem as NodeAdminSettingRow;

            Button_Set.IsEnabled = nodeAdminSettingRow?.IsPlatformSettable == true;
            Button_Reset.IsEnabled = Button_Set.IsEnabled;
            Button_Set_Account.IsEnabled = userId_Settings is not null && nodeAdminSettingRow?.IsAccountSettable == true;
            Button_Reset_Account.IsEnabled = Button_Set_Account.IsEnabled;
        }

        private async void Button_ClearDispute_Click(object sender, RoutedEventArgs e)
        {
            if (DataGrid_Nodes.SelectedItem is not NodeAdminNode nodeAdminNode)
            {
                return;
            }

            await ActAsync(
                "Clear dispute",
                $"Clears the dispute mark of machine '{nodeAdminNode.Name}'. It is chosen again for any job, and its owners are told.",
                $"{Constants.NodeAdminUri.Nodes}/{nodeAdminNode.Id:D}/dispute/clear",
                x => new NodeReasonRequest(x),
                x => Counts("Clear dispute", x));
        }

        private async void Button_Disconnect_Click(object sender, RoutedEventArgs e)
        {
            if (ComboBox_Owners.SelectedItem is not ComboBoxItem { Tag: int userId } comboBoxItem)
            {
                return;
            }

            await ActAsync(
                "Disconnect all machines of this account",
                $"Account {comboBoxItem.Content}. This is the second step, after the account has a new password.\nIts machines are disconnected and its jobs and workflows end. No results, scripts or settings are deleted.",
                $"{Constants.NodeAdminUri.Accounts}/{userId.ToString(CultureInfo.InvariantCulture)}/disconnect",
                x => new NodeReasonRequest(x),
                x => Counts("Disconnect", x));
        }

        private async void Button_Withdraw_Click(object sender, RoutedEventArgs e)
        {
            if (DataGrid_Packages.SelectedItem is not NodeAdminPackage nodeAdminPackage)
            {
                return;
            }

            await ActAsync(
                "Withdraw package",
                $"Package '{nodeAdminPackage.Name}' {nodeAdminPackage.Version}. No new job takes it; running jobs still finish.",
                $"{Constants.NodeAdminUri.Packages}/{nodeAdminPackage.Id:D}/disable",
                x => new NodeReasonRequest(x),
                x => "Withdraw package: done.");
        }

        private async void Button_Stop_Package_Click(object sender, RoutedEventArgs e)
        {
            if (DataGrid_Packages.SelectedItem is not NodeAdminPackage nodeAdminPackage)
            {
                return;
            }

            await ActAsync(
                "Stop now",
                $"Package '{nodeAdminPackage.Name}' {nodeAdminPackage.Version}. Its running jobs end within about 5 s on every machine that is online, without the grace period, their late results are refused, and the package is withdrawn.",
                $"{Constants.NodeAdminUri.Packages}/{nodeAdminPackage.Id:D}/stop",
                x => new NodeReasonRequest(x),
                x => Counts("Stop now", x));
        }

        private async void Button_Stop_Click(object sender, RoutedEventArgs e)
        {
            await ActAsync(
                "Stop now, everything",
                "Every running job ends within about 5 s on every machine that is online, without the grace period, and their late results are refused. The stop holds until Resume.",
                Constants.NodeAdminUri.Stop,
                x => new NodeReasonRequest(x),
                x => Counts("Stop now, everything", x));
        }

        private async void Button_Resume_Click(object sender, RoutedEventArgs e)
        {
            await ActAsync(
                "Resume",
                "Ends \"Stop now, everything\": jobs run again.",
                Constants.NodeAdminUri.Resume,
                x => new NodeReasonRequest(x),
                x => "Resume: done.");
        }

        private async void Button_Set_Click(object sender, RoutedEventArgs e)
        {
            await SetSettingAsync(false, false);
        }

        private async void Button_Reset_Click(object sender, RoutedEventArgs e)
        {
            await SetSettingAsync(false, true);
        }

        private async void Button_Set_Account_Click(object sender, RoutedEventArgs e)
        {
            await SetSettingAsync(true, false);
        }

        private async void Button_Reset_Account_Click(object sender, RoutedEventArgs e)
        {
            await SetSettingAsync(true, true);
        }
    }
}

using System.Windows;
using System.Windows.Controls;

namespace DiGi.GIS.PostgreSQL.UI.Windows
{
    /// <summary>
    /// The confirmation of an action of the "DiGi Node" page: what will happen, and the reason, which the server logs.
    /// </summary>
    public partial class NodeAdminReasonWindow : Window
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminReasonWindow"/> class.
        /// </summary>
        /// <param name="title">The action.</param>
        /// <param name="message">What will happen.</param>
        public NodeAdminReasonWindow(string title, string message)
        {
            InitializeComponent();

            Title = title;
            TextBlock_Message.Text = message;
            TextBox_Reason.Focus();
        }

        /// <summary>
        /// Gets the reason that was entered, without surrounding spaces.
        /// </summary>
        public string Reason => TextBox_Reason.Text.Trim();

        private void TextBox_Reason_TextChanged(object sender, TextChangedEventArgs e)
        {
            Button_OK.IsEnabled = Reason.Length != 0;
        }

        private void Button_OK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
    }
}

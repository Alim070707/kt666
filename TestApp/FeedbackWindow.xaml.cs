using System.Windows;

namespace TestApp
{
    public partial class FeedbackWindow : Window
    {
        public FeedbackWindow()
        {
            InitializeComponent();
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            lblStatus.Text = "Спасибо, " + txtName.Text + "! Сообщение отправлено.";
            lblStatus.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtMessage.Text = "";
            lblStatus.Text = "";
        }
    }
}
using System.Text.RegularExpressions;
using System.Windows;

namespace TestApp
{
    public partial class MainWindow : Window
    {
        private const string DEFAULT_EMAIL = "admin@example.com";
        private const string DEFAULT_PASSWORD = "admin_P4SSWORD";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            lblEmailError.Text = "";
            lblPasswordError.Text = "";
            lblMessage.Text = "";

            string email = txtEmail.Text;
            string password = txtPassword.Password;

            // Email validation
            if (string.IsNullOrWhiteSpace(email))
            {
                lblEmailError.Text = "Введите email";
                return;
            }
            if (!Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
            {
                lblEmailError.Text = "Неверный формат email";
                return;
            }

            // Password validation
            if (string.IsNullOrWhiteSpace(password))
            {
                lblPasswordError.Text = "Введите пароль";
                return;
            }
            if (password.Length < 8)
            {
                lblPasswordError.Text = "Пароль должен быть не менее 8 символов";
                return;
            }
            if (!Regex.IsMatch(password, "[A-Z]"))
            {
                lblPasswordError.Text = "Пароль должен содержать заглавную букву";
                return;
            }
            if (!Regex.IsMatch(password, "[a-z]"))
            {
                lblPasswordError.Text = "Пароль должен содержать строчную букву";
                return;
            }
            if (!Regex.IsMatch(password, "[0-9]"))
            {
                lblPasswordError.Text = "Пароль должен содержать цифру";
                return;
            }
            if (!Regex.IsMatch(password, "[!@#$%^&*()_+]"))
            {
                lblPasswordError.Text = "Пароль должен содержать спецсимвол (!@#$%^&*()_+)";
                return;
            }

            // Check credentials
            if (email == DEFAULT_EMAIL && password == DEFAULT_PASSWORD)
            {
                lblMessage.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
                lblMessage.Text = "Успешный вход!";

                // Открываем окно обратной связи
                FeedbackWindow feedback = new FeedbackWindow();
                feedback.Show();
                this.Close();
            }
            else
            {
                lblMessage.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
                lblMessage.Text = "Неверный email или пароль";
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtEmail.Text = "";
            txtPassword.Password = "";
            lblEmailError.Text = "";
            lblPasswordError.Text = "";
            lblMessage.Text = "";
        }
    }
}
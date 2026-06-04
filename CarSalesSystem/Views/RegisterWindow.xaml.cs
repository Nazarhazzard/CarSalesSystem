using CarSalesSystem.Models;
using CarSalesSystem.Services;
using System.Windows;
using System.Windows.Controls;

namespace CarSalesSystem.Views
{
    public partial class RegisterWindow : Window
    {
        private readonly AuthService _authService =
            new AuthService();

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(
            object sender,
            RoutedEventArgs e)
{
    if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) ||
        string.IsNullOrWhiteSpace(LoginTextBox.Text) ||
        string.IsNullOrWhiteSpace(PasswordBox.Password))
    {
        MessageBox.Show("Заповніть усі поля");
        return;
    }

    if (PasswordBox.Password != ConfirmPasswordBox.Password)
    {
        MessageBox.Show("Паролі не співпадають");
        return;
    }

            string role =
            (RoleComboBox.SelectedItem as ComboBoxItem)?
            .Content?.ToString()
            ?? "Customer";

            bool result =
                _authService.Register(
                    FullNameTextBox.Text,
                    LoginTextBox.Text,
                    PasswordBox.Password,
                    role);

            if (!result)
            {
                MessageBox.Show("Такий логін вже існує");
                return;
            }

            if (role == "Customer")
            {
                CustomerService customerService =
                    new CustomerService();

                if (!customerService.ExistsByName(
                    FullNameTextBox.Text))
                {
                    customerService.AddCustomer(
                        new Customer
                        {
                            Id = Guid.NewGuid(),

                            FullName =
                                FullNameTextBox.Text,

                            PhoneNumber = "",

                            Email = "",

                            Address = "",

                            CreatedAt =
                                DateTime.Now
                        });
                }
            }

            MessageBox.Show("Реєстрація успішна");
                Close();
        }
    }
}
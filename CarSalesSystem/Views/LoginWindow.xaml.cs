using CarSalesSystem.Models;
using CarSalesSystem.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CarSalesSystem.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService =
            new AuthService();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            RegisterWindow registerWindow =
                new RegisterWindow();

            registerWindow.ShowDialog();
        }

        private void LoginButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            User? user =
                _authService.Login(
                    LoginTextBox.Text,
                    PasswordBox.Password);

            if (user == null)
            {
                MessageBox.Show(
                    "Невірний логін або пароль");

                return;
            }

            CurrentUserService.Login =
                user.Login;

            CurrentUserService.FullName =
                user.FullName;

            CurrentUserService.Role =
                user.Role;

            MainWindow window =
                new MainWindow();

            Application.Current.MainWindow =
                window;

            window.Show();

            Close();
        }

        private void ExitApplicationButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void ShowPasswordCheckBox_Checked(
            object sender,
            RoutedEventArgs e)
        {
            PasswordTextBox.Text =
                PasswordBox.Password;

            PasswordBox.Visibility =
                Visibility.Collapsed;

            PasswordTextBox.Visibility =
                Visibility.Visible;
        }

        private void ShowPasswordCheckBox_Unchecked(
            object sender,
            RoutedEventArgs e)
        {
            PasswordBox.Password =
                PasswordTextBox.Text;

            PasswordTextBox.Visibility =
                Visibility.Collapsed;

            PasswordBox.Visibility =
                Visibility.Visible;
        }
    }
}
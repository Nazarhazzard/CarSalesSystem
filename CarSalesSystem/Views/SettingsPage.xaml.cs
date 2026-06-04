using System;
using System.Windows;
using System.Windows.Controls;
using CarSalesSystem.Services;
using CarSalesSystem.Views;

namespace CarSalesSystem.Views
{
    public partial class SettingsPage : Page
    {
        private readonly AuthService _authService =
            new AuthService();

        public SettingsPage()
        {
            InitializeComponent();

            UsernameTextBlock.Text =
                $"Користувач: {CurrentUserService.FullName}";

            RoleTextBlock.Text =
                $"Роль: {CurrentUserService.Role}";
        }

        private void ChangePassword_Click(
            object sender,
            RoutedEventArgs e)
        {
            string currentPassword =
                CurrentPasswordBox.Password;

            string newPassword =
                NewPasswordBox.Password;

            string confirmPassword =
                ConfirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                MessageBox.Show(
                    "Введіть поточний пароль");
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show(
                    "Новий пароль повинен містити мінімум 6 символів");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show(
                    "Паролі не співпадають");
                return;
            }

            bool result =
                _authService.ChangePassword(
                    CurrentUserService.Login,
                    currentPassword,
                    newPassword);

            if (!result)
            {
                MessageBox.Show(
                    "Невірний поточний пароль");
                return;
            }

            MessageBox.Show(
                "Пароль успішно змінено");

            CurrentPasswordBox.Clear();
            NewPasswordBox.Clear();
            ConfirmPasswordBox.Clear();
        }

        private void Logout_Click(
            object sender,
            RoutedEventArgs e)
        {
            var result =
                MessageBox.Show(
                    "Вийти з акаунта?",
                    "Підтвердження",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            LoginWindow loginWindow =
                new LoginWindow();

            loginWindow.Show();

            Window.GetWindow(this)?.Close();
        }

        private void UkrainianLanguage_Click(
            object sender,
            RoutedEventArgs e)
        {
            LanguageService.SetLanguage("UA");
        }

        private void EnglishLanguage_Click(
            object sender,
            RoutedEventArgs e)
        {
            LanguageService.SetLanguage("EN");
        }

        private void DarkTheme_Click(
            object sender,
            RoutedEventArgs e)
        {
            ThemeService.SetTheme("DarkTheme");
        }

        private void LightTheme_Click(
            object sender,
            RoutedEventArgs e)
        {
            ThemeService.SetTheme("LightTheme");
        }
    }
}
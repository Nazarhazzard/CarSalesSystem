using System.Windows;
using System.Windows.Controls;
using CarSalesSystem.Services;
using CarSalesSystem.Models;

namespace CarSalesSystem.Views
{
    public partial class CustomersPage : Page
    {
        private readonly CustomerService _customerService =
            new CustomerService();

        public CustomersPage()
        {
            InitializeComponent();

            LoadCustomers();
        }

        private void LoadCustomers()
        {
            CustomersDataGrid.ItemsSource =
                _customerService.GetAllCustomers();
        }

        private void DeleteCustomerButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.Tag is not Customer customer)
                return;

            var result =
                MessageBox.Show(
                    $"Видалити клієнта {customer.FullName}?",
                    "Підтвердження",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            _customerService.DeleteCustomer(customer.Id);

            LoadCustomers();
        }

        private void SearchCustomerTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            string search =
                SearchCustomerTextBox.Text.ToLower();

            CustomersDataGrid.ItemsSource =
                _customerService
                .GetAllCustomers()
                .Where(c =>
                    c.FullName.ToLower().Contains(search) ||
                    c.PhoneNumber.ToLower().Contains(search) ||
                    c.Email.ToLower().Contains(search))
                .ToList();
        }

        private void CustomerSortComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            string sort =
                (CustomerSortComboBox.SelectedItem
                as ComboBoxItem)?
                .Content.ToString() ?? "";

            var customers =
                _customerService.GetAllCustomers();

            if (sort == "ПІБ А-Я")
            {
                customers =
                    customers.OrderBy(
                        c => c.FullName)
                    .ToList();
            }

            if (sort == "ПІБ Я-А")
            {
                customers =
                    customers.OrderByDescending(
                        c => c.FullName)
                    .ToList();
            }

            CustomersDataGrid.ItemsSource =
                customers;
        }

        private void AddCustomerButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            AddCustomerWindow window =
                new AddCustomerWindow();

            window.ShowDialog();

            LoadCustomers();
        }

        private void EditCustomerButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.Tag is not Customer customer)
                return;

            EditCustomerWindow window =
                new EditCustomerWindow(customer);

            window.ShowDialog();

            LoadCustomers();
        }
    }
}
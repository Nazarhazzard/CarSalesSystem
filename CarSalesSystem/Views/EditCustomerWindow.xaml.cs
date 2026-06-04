using System.Windows;
using CarSalesSystem.Models;
using CarSalesSystem.Services;

namespace CarSalesSystem.Views
{
    public partial class EditCustomerWindow : Window
    {
        private readonly CustomerService _customerService =
            new CustomerService();

        private Customer _customer;

        public EditCustomerWindow(Customer customer)
        {
            InitializeComponent();

            _customer = customer;

            FullNameTextBox.Text =
                customer.FullName;

            PhoneTextBox.Text =
                customer.PhoneNumber;

            EmailTextBox.Text =
                customer.Email;

            AddressTextBox.Text =
                customer.Address;
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            _customer.FullName =
                FullNameTextBox.Text;

            _customer.PhoneNumber =
                PhoneTextBox.Text;

            _customer.Email =
                EmailTextBox.Text;

            _customer.Address =
                AddressTextBox.Text;

            _customerService.UpdateCustomer(_customer);

            MessageBox.Show(
                "Клієнта успішно оновлено");

            Close();
        }
    }
}
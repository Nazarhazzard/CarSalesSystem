using System;
using System.Windows;
using CarSalesSystem.Models;
using CarSalesSystem.Services;

namespace CarSalesSystem.Views
{
    public partial class AddCustomerWindow : Window
    {
        private readonly CustomerService _customerService =
            new CustomerService();

        public AddCustomerWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                Customer customer =
                    new Customer
                    {
                        Id = Guid.NewGuid(),

                        FullName =
                            FullNameTextBox.Text,

                        PhoneNumber =
                            PhoneTextBox.Text,

                        Email =
                            EmailTextBox.Text,

                        Address =
                            AddressTextBox.Text,

                        CreatedAt =
                            DateTime.Now
                    };

                _customerService
                    .AddCustomer(customer);

                MessageBox.Show(
                    "Клієнта успішно додано");

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Помилка");
            }
        }
    }
}
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CarSalesSystem.Models;
using CarSalesSystem.Services;

namespace CarSalesSystem.Views
{
    public partial class RentalWindow : Window
    {
        private readonly CarService _carService =
            new CarService();

        private readonly CustomerService _customerService =
            new CustomerService();

        private readonly RentalService _rentalService =
            new RentalService();

        public RentalWindow()
        {
            InitializeComponent();

            LoadData();
        }

        private void LoadData()
        {
            CarComboBox.ItemsSource =
                _carService.GetAllCars()
                .Where(c => c.Status == "Available")
                .ToList();

            CustomerComboBox.ItemsSource =
                _customerService.GetAllCustomers();

            CarComboBox.DisplayMemberPath = "Brand";
            CustomerComboBox.DisplayMemberPath = "FullName";
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (CarComboBox.SelectedItem is not Car car)
                return;

            if (CustomerComboBox.SelectedItem is not Customer customer)
                return;

            if (TypeComboBox.SelectedItem is not ComboBoxItem selectedType)
            {
                MessageBox.Show("Оберіть тип угоди");
                return;
            }

            string type =
                selectedType.Content?.ToString() ?? "";

            Rental rental =
                new Rental
                {
                    Id = Guid.NewGuid(),

                    CarId = car.Id,

                    CustomerId = customer.Id,

                    StartDate =
                        StartDatePicker.SelectedDate ??
                        DateTime.Now,

                    EndDate =
                        EndDatePicker.SelectedDate ??
                        DateTime.Now,

                    Status = "Active",

                    Type = type,

                    TotalPrice = car.Price
                };

            _rentalService.AddRental(rental);

            if (type == "Продаж")
            {
                car.Status = "Sold";
            }
            else
            {
                car.Status = "Reserved";
            }

            _carService.UpdateCar(car);

            MessageBox.Show(
                "Угоду оформлено");

            Close();
        }
    }
}

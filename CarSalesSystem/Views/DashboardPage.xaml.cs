using CarSalesSystem.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarSalesSystem.Views
{
    public partial class DashboardPage : Page
    {
        private readonly CustomerService _customerService =
            new CustomerService();

        private readonly RentalService _rentalService =
            new RentalService();

        private readonly CarService _carService =
            new CarService();

        private readonly OrderService _orderService =
            new OrderService();

        public DashboardPage()
        {
            InitializeComponent();

            LoadStatistics();
        }

        private void LoadStatistics()
        {
            var cars =
                _carService.GetAllCars();

            var customers =
                _customerService.GetAllCustomers();

            var rentals =
                _rentalService.GetAllRentals();

            var orders =
                _orderService.GetAllOrders();

            TotalCarsTextBlock.Text =
                cars.Count.ToString();

            AvailableCarsTextBlock.Text =
                cars.Count(c => c.Status == "Available")
                .ToString();

            SoldCarsTextBlock.Text =
                cars.Count(c => c.Status == "Sold")
                .ToString();

            CustomersTextBlock.Text =
                customers.Count.ToString();

            RentalsTextBlock.Text =
                rentals.Count(r => r.Status == "Active")
                .ToString();

            RevenueTextBlock.Text =
                "$ " +
                rentals.Sum(r => r.TotalPrice)
                .ToString("N0");

            OrdersTextBlock.Text =
                orders.Count.ToString();

            SalesTextBlock.Text =
                rentals.Count(r =>
                    r.Type == "Продаж")
                .ToString();
        }
    }
}
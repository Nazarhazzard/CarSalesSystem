using System;
using System.Linq;
using System.Windows;
using CarSalesSystem.Models;
using CarSalesSystem.Services;

namespace CarSalesSystem.Views
{
    public partial class CreateRentalWindow : Window
    {
        private readonly CustomerService _customerService =
            new CustomerService();

        private readonly Order _order;

        private readonly RentalService _rentalService =
            new RentalService();

        private readonly OrderService _orderService =
            new OrderService();

        private readonly CarService _carService =
            new CarService();

        public CreateRentalWindow(
            Order order)
        {
            InitializeComponent();

            _order = order;

            CustomerTextBox.Text =
                order.CustomerName;

            CarTextBox.Text =
                order.CarName;

            TypeTextBox.Text =
                order.Type;
        }

        private void CreateDealButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            decimal price;

            if (!decimal.TryParse(
                PriceTextBox.Text,
                out price))
            {
                MessageBox.Show(
                    "Введіть коректну суму");

                return;
            }

            var customer =
                _customerService.GetCustomerByName(
                    _order.CustomerName);

            if (customer == null)
            {
                MessageBox.Show(
                    "Клієнт не знайдений у базі");

                return;
            }

            Rental rental =
    new Rental
    {
        Id = Guid.NewGuid(),

        CarId =
            _order.CarId,

        CustomerId =
            customer.Id,

        StartDate =
            DateTime.Now,

        EndDate =
            DateTime.Now.AddDays(30),

        Type =
            _order.Type,

        Status =
            "Активна",

        TotalPrice =
            price
    };

            _rentalService.AddRental(
                rental);

            UpdateOrder();

            UpdateCar();

            MessageBox.Show(
                "Угоду створено");

            Close();
        }

        private void UpdateOrder()
        {
            var orders =
                _orderService.GetAllOrders();

            var order =
                orders.FirstOrDefault(
                    o => o.Id == _order.Id);

            if (order == null)
                return;

            order.Status =
                "Підтверджено";

            _orderService.UpdateOrders(
                orders);
        }

        private void UpdateCar()
        {
            var cars =
                _carService.GetAllCars();

            var car =
                cars.FirstOrDefault(
                    c => c.Id == _order.CarId);

            if (car == null)
                return;

            if (_order.Type == "Продаж")
            {
                car.Status =
                    "Продано";
            }
            else
            {
                car.Status =
                    "В оренді";
            }

            _carService.UpdateCars(
                cars);
        }
    }
}
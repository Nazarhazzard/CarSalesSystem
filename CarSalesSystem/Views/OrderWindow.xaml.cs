using System;
using System.Windows;
using System.Windows.Controls;
using CarSalesSystem.Models;
using CarSalesSystem.Services;

namespace CarSalesSystem.Views
{
    public partial class OrderWindow : Window
    {
        private readonly Car _car;

        private readonly OrderService _orderService =
            new OrderService();

        public OrderWindow(Car car)
        {
            InitializeComponent();

            _car = car;

            CarTextBlock.Text =
                $"{car.Brand} {car.Model}";

            TypeComboBox.SelectedIndex = 0;
        }

        private void CreateOrder_Click(
            object sender,
            RoutedEventArgs e)
        {
            string type =
                (TypeComboBox.SelectedItem as ComboBoxItem)?
                .Content?
                .ToString()
                ?? "Оренда";

            Order order =
                new Order
                {
                    Id = Guid.NewGuid(),

                    CustomerLogin =
                        CurrentUserService.Login,

                    CustomerName =
                        CurrentUserService.FullName,

                    CarId =
                        _car.Id,

                    CarName =
                        $"{_car.Brand} {_car.Model}",

                    Type =
                        type,

                    Status =
                        "Очікує",

                    CreatedAt =
                        DateTime.Now
                };

            _orderService.AddOrder(order);

            MessageBox.Show(
                "Замовлення створено");

            Close();
        }
    }
}
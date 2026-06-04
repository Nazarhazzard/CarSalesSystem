using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CarSalesSystem.Models;
using CarSalesSystem.Services;

namespace CarSalesSystem.Views
{
    public partial class OrdersPage : Page
    {
        private readonly OrderService _orderService =
            new OrderService();

        public OrdersPage()
        {
            InitializeComponent();

            LoadOrders();
        }

        private void LoadOrders()
        {
            OrdersDataGrid.ItemsSource =
                _orderService.GetAllOrders();
        }

        private void CreateDealButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.Tag is not Order order)
                return;

            CreateRentalWindow window =
                new CreateRentalWindow(order);

            window.ShowDialog();

            LoadOrders();

            LoadOrders();
        }

        private void StatusFilterComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            string status =
                (StatusFilterComboBox.SelectedItem
                as ComboBoxItem)?
                .Content.ToString() ?? "";

            if (status == "Усі")
            {
                LoadOrders();
                return;
            }

            OrdersDataGrid.ItemsSource =
                _orderService
                .GetAllOrders()
                .Where(o => o.Status == status)
                .ToList();
        }
    }
}
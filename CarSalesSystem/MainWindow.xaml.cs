using CarSalesSystem.Services;
using CarSalesSystem.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CarSalesSystem
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            UserRoleTextBlock.Text =
                CurrentUserService.Role;

            if (CurrentUserService.Role == "Customer")
            {
                CustomersBtn.Visibility =
                    Visibility.Collapsed;

                SalesBtn.Visibility =
                    Visibility.Collapsed;

                ContractsBtn.Visibility =
                    Visibility.Collapsed;

                OrdersBtn.Visibility =
                    Visibility.Collapsed;
            }
        }

        private void DashboardBtn_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainFrame.Navigate(
                new DashboardPage());
        }

        private void CarsBtn_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainFrame.Navigate(
                new CarsPage());
        }

        private void CustomersBtn_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainFrame.Navigate(
                new CustomersPage());
        }

        private void OrdersBtn_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainFrame.Navigate(
                new OrdersPage());
        }

        private void SalesBtn_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainFrame.Navigate(
                new SalesHistoryPage());
        }

        private void ContractsBtn_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainFrame.Navigate(
                new RentalsPage());
        }

        private void SettingsBtn_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainFrame.Navigate(
                new SettingsPage());
        }

        private void ExitApplicationButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
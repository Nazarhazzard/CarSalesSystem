using CarSalesSystem.Models;
using CarSalesSystem.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CarSalesSystem.Views
{
    public partial class SalesHistoryPage : Page
    {
        private readonly RentalService _rentalService =
            new RentalService();

        private readonly CustomerService _customerService =
            new CustomerService();

        private readonly CarService _carService =
            new CarService();

        private int _currentPage = 1;

        private int _pageSize = 10;

        private List<RentalViewModel> _filteredSales = new();

        public SalesHistoryPage()
        {
            InitializeComponent();

            PageSizeComboBox.SelectedIndex = 0;

            LoadSales();
        }

        private void LoadSales()
        {
            var rentals =
                _rentalService.GetAllRentals()
                .Where(r => r.Type == "Продаж")
                .ToList();

            var cars =
                _carService.GetAllCars();

            var customers =
                _customerService.GetAllCustomers();

            var sales =
                rentals.Select(r =>
                {
                    var car =
                        cars.FirstOrDefault(
                            c => c.Id == r.CarId);

                    var customer =
                        customers.FirstOrDefault(
                            c => c.Id == r.CustomerId);

                    return new RentalViewModel
                    {
                        Id = r.Id,

                        CarName =
                            $"{car?.Brand} {car?.Model}",

                        CustomerName =
                            customer?.FullName ?? "",

                        StartDate =
                            r.StartDate,

                        TotalPrice =
                            r.TotalPrice
                    };
                })
                .ToList();

            _filteredSales = sales;

            UpdatePagination();

            decimal totalRevenue =
                sales.Sum(s => s.TotalPrice);

            TotalRevenueTextBlock.Text =
                $"Загальний дохід: {totalRevenue}$";
        }

        private void UpdatePagination()
        {
            SalesItemsControl.ItemsSource =
                _filteredSales
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            int totalPages =
                (int)Math.Ceiling(
                    (double)_filteredSales.Count /
                    _pageSize);

            PageTextBlock.Text =
                $"Сторінка {_currentPage} із {Math.Max(totalPages, 1)}";
        }

        private void PreviousPage_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;

                UpdatePagination();
            }
        }

        private void NextPage_Click(
            object sender,
            RoutedEventArgs e)
        {
            int totalPages =
                (int)Math.Ceiling(
                    (double)_filteredSales.Count /
                    _pageSize);

            if (_currentPage < totalPages)
            {
                _currentPage++;

                UpdatePagination();
            }
        }

        private void PageSizeComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (PageSizeComboBox.SelectedItem
                is ComboBoxItem item &&
                int.TryParse(
                    item.Content?.ToString(),
                    out int pageSize))
            {
                _pageSize = pageSize;

                _currentPage = 1;

                UpdatePagination();
            }
        }
    }
}
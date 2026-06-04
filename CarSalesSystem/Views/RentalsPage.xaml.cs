using CarSalesSystem.Models;
using CarSalesSystem.Services;
using System.Windows;
using System.Windows.Controls;

namespace CarSalesSystem.Views
{
    public partial class RentalsPage : Page
    {
        private readonly RentalService _rentalService =
            new RentalService();
        private readonly CustomerService _customerService =
            new CustomerService();

        private readonly CarService _carService =
            new CarService();

        private readonly PdfContractService _pdfService =
            new PdfContractService();

        public RentalsPage()
        {
            InitializeComponent();

            LoadRentals();
        }

        private void LoadRentals()
        {
            var rentals =
                _rentalService.GetAllRentals();

            var cars =
                _carService.GetAllCars();

            var customers =
                _customerService.GetAllCustomers();

            var viewModels =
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

                        CustomerName =
                            customer?.FullName ?? "",

                        CarName =
                            $"{car?.Brand} {car?.Model}",

                        Type = r.Type,

                        Status = r.Status,

                        StartDate = r.StartDate,

                        EndDate = r.EndDate,

                        TotalPrice = r.TotalPrice
                    };
                })
                .ToList();

            RentalsDataGrid.ItemsSource =
                viewModels;
        }

        private void GeneratePdfButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.Tag is not Guid rentalId)
                return;

            var rental =
                _rentalService
                .GetAllRentals()
                .FirstOrDefault(
                    r => r.Id == rentalId);

            if (rental == null)
                return;

            var customer =
                _customerService
                .GetAllCustomers()
                .FirstOrDefault(
                    c => c.Id == rental.CustomerId);

            var car =
                _carService
                .GetAllCars()
                .FirstOrDefault(
                    c => c.Id == rental.CarId);

            if (customer == null || car == null)
                return;

            _pdfService.GenerateContract(
                rental,
                customer,
                car);
        }

        private void SearchRentalTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            string search =
                SearchRentalTextBox.Text.ToLower();

            RentalsDataGrid.ItemsSource =
                ((List<RentalViewModel>)
                RentalsDataGrid.ItemsSource)
                .Where(r =>
                    r.CustomerName
                    .ToLower()
                    .Contains(search)
                    ||
                    r.CarName
                    .ToLower()
                    .Contains(search))
                .ToList();
        }

        private void RentalSortComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            string sort =
                (RentalSortComboBox.SelectedItem
                as ComboBoxItem)?
                .Content.ToString() ?? "";

            var rentals =
                (List<RentalViewModel>)
                RentalsDataGrid.ItemsSource;

            if (sort == "Сума ↑")
            {
                rentals =
                    rentals.OrderBy(
                        r => r.TotalPrice)
                    .ToList();
            }

            if (sort == "Сума ↓")
            {
                rentals =
                    rentals.OrderByDescending(
                        r => r.TotalPrice)
                    .ToList();
            }

            RentalsDataGrid.ItemsSource =
                rentals;
        }

        private void NewRentalButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            RentalWindow window =
                new RentalWindow();

            window.ShowDialog();

            LoadRentals();
        }
    }
}
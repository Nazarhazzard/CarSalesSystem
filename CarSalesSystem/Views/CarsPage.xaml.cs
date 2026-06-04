using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CarSalesSystem.Services;
using System.Linq;
using CarSalesSystem.Models;

namespace CarSalesSystem.Views
{
    public partial class CarsPage : Page
    {
        private readonly CarService _carService =
            new CarService();

        private int _currentPage = 1;

        private int _pageSize = 10;

        private List<Car> _filteredCars = new();

        public CarsPage()
        {
            InitializeComponent();

            PageSizeComboBox.SelectedIndex = 0;

            LoadCars();
            LoadBrands();

            if (CurrentUserService.Role == "Customer")
            {
                AddCarButton.Visibility =
                    Visibility.Collapsed;
            }
        }

        private void LoadCars()
        {
            _filteredCars =
                _carService.GetAllCars();

            UpdatePagination();
        }

        private void AddCarButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            AddCarWindow window =
                new AddCarWindow();

            window.ShowDialog();

            LoadCars();
        }

        private void DeleteButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.Tag is Guid carId)
            {
                _carService.DeleteCar(carId);
                LoadCars();
            }
        }

        private void BrandFilterComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (BrandFilterComboBox.SelectedItem == null)
                return;

            string brand =
                BrandFilterComboBox.SelectedItem?.ToString() ?? "";

            if (brand == "Усі")
            {
                LoadCars();
                return;
            }

            CarsItemsControl.ItemsSource =
                _carService.GetAllCars()
                .Where(c => c.Brand == brand)
                .ToList();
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
                CarsItemsControl.ItemsSource =
                    _carService.GetAllCars();

                return;
            }

            CarsItemsControl.ItemsSource =
                _carService
                .GetAllCars()
                .Where(c => c.Status == status)
                .ToList();
        }

        private void SortComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            string sort =
                (SortComboBox.SelectedItem
                as ComboBoxItem)?
                .Content.ToString() ?? "";

            var cars =
                _carService.GetAllCars();

            switch (sort)
            {
                case "Ціна ↑":
                    cars =
                        cars.OrderBy(c => c.Price)
                        .ToList();
                    break;

                case "Ціна ↓":
                    cars =
                        cars.OrderByDescending(c => c.Price)
                        .ToList();
                    break;

                case "Рік ↑":
                    cars =
                        cars.OrderBy(c => c.Year)
                        .ToList();
                    break;

                case "Рік ↓":
                    cars =
                        cars.OrderByDescending(c => c.Year)
                        .ToList();
                    break;
            }

            CarsItemsControl.ItemsSource =
                cars;
        }

        private void EditButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.Tag is not Car car)
                return;

            EditCarWindow window =
                new EditCarWindow(car);

            window.ShowDialog();

            LoadCars();
        }

        private void OrderButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.Tag is not Car car)
                return;

            OrderWindow window =
                new OrderWindow(car);

            window.ShowDialog();
        }

        private void SearchTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            string search =
                SearchTextBox.Text.ToLower();

            CarsItemsControl.ItemsSource =
                _carService.GetAllCars()
                .Where(c =>
                    c.Brand.ToLower().Contains(search) ||
                    c.Model.ToLower().Contains(search))
                .ToList();
        }

        private void LoadBrands()
        {
            var brands =
                _carService.GetAllCars()
                .Select(c => c.Brand)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            brands.Insert(0, "Усі");

            BrandFilterComboBox.ItemsSource = brands;

            BrandFilterComboBox.SelectedIndex = 0;
        }

        private void EditButton_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            if (CurrentUserService.Role != "Customer")
                return;

            if (sender is Button button)
            {
                button.Visibility =
                    Visibility.Collapsed;
            }
        }

        private void DeleteButton_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            if (CurrentUserService.Role != "Customer")
                return;

            if (sender is Button button)
            {
                button.Visibility =
                    Visibility.Collapsed;
            }
        }

        private void OrderButton_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            button.Visibility =
                CurrentUserService.Role == "Customer"
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        private void UpdatePagination()
        {
            CarsItemsControl.ItemsSource =
                _filteredCars
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            int totalPages =
                (int)Math.Ceiling(
                    (double)_filteredCars.Count /
                    _pageSize);

            PageTextBlock.Text =
                $"Сторінка {_currentPage} із {totalPages}";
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
                    (double)_filteredCars.Count /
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
                is ComboBoxItem item)
            {
                if (int.TryParse(
                    item.Content?.ToString(),
                    out int pageSize))
                {
                    _pageSize = pageSize;

                    _currentPage = 1;

                    UpdatePagination();
                }

                _currentPage = 1;

                UpdatePagination();
            }
        }
    }
}

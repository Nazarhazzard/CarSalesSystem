using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CarSalesSystem.Models;
using CarSalesSystem.Services;

namespace CarSalesSystem.Views
{
    public partial class EditCarWindow : Window
    {
        private readonly CarService _carService =
            new CarService();

        private Car _car;

        private string _selectedImagePath = "";

        public EditCarWindow(Car car)
        {
            InitializeComponent();

            _car = car;

            LoadData();
        }

        private void LoadData()
        {
            BrandTextBox.Text = _car.Brand;
            ModelTextBox.Text = _car.Model;
            YearTextBox.Text = _car.Year.ToString();
            PriceTextBox.Text = _car.Price.ToString();
            VinTextBox.Text = _car.VIN;
            ColorTextBox.Text = _car.Color;
            FuelTextBox.Text = _car.FuelType;
            TransmissionTextBox.Text = _car.Transmission;
            MileageTextBox.Text = _car.Mileage.ToString();

            ImagePathTextBox.Text = _car.ImagePath;
            _selectedImagePath = _car.ImagePath;

            foreach (ComboBoxItem item in StatusComboBox.Items)
            {
                if (item.Content.ToString() == _car.Status)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void ChooseImageButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialog =
                new OpenFileDialog();

            dialog.Filter =
                "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                _selectedImagePath =
                    dialog.FileName;

                ImagePathTextBox.Text =
                    dialog.FileName;
            }
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                string savedImagePath =
                    _car.ImagePath;

                if (!string.IsNullOrEmpty(_selectedImagePath) &&
                    File.Exists(_selectedImagePath))
                {
                    string imagesFolder =
                        Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory,
                            "Resources",
                            "CarImages");

                    Directory.CreateDirectory(imagesFolder);

                    string fileName =
                        Guid.NewGuid() +
                        Path.GetExtension(_selectedImagePath);

                    string destinationPath =
                        Path.Combine(
                            imagesFolder,
                            fileName);

                    File.Copy(
                        _selectedImagePath,
                        destinationPath,
                        true);

                    savedImagePath =
                        destinationPath;
                }

                _car.Brand = BrandTextBox.Text;
                _car.Model = ModelTextBox.Text;
                _car.Year = int.Parse(YearTextBox.Text);
                _car.Price = decimal.Parse(PriceTextBox.Text);
                _car.VIN = VinTextBox.Text;
                _car.Color = ColorTextBox.Text;
                _car.FuelType = FuelTextBox.Text;
                _car.Transmission = TransmissionTextBox.Text;
                _car.Mileage = int.Parse(MileageTextBox.Text);

                if (StatusComboBox.SelectedItem is ComboBoxItem selectedStatus)
                {
                    _car.Status =
                        selectedStatus.Content?.ToString() ?? "";
                }

                _car.ImagePath = savedImagePath;

                _carService.UpdateCar(_car);

                MessageBox.Show(
                    "Автомобіль успішно оновлено");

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
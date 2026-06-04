using System;
using System.Windows;
using CarSalesSystem.Models;
using CarSalesSystem.Services;
using Microsoft.Win32;
using System.IO;

namespace CarSalesSystem.Views
{
    public partial class AddCarWindow : Window
    {
        private string _selectedImagePath = "";

        private readonly CarService _carService =
            new CarService();

        public AddCarWindow()
        {
            InitializeComponent();
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            string savedImagePath = "";

            if (!string.IsNullOrEmpty(_selectedImagePath))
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

            Car car = new Car
            {
                Id = Guid.NewGuid(),
                Brand = BrandTextBox.Text,
                Model = ModelTextBox.Text,
                Year = int.Parse(YearTextBox.Text),
                Price = decimal.Parse(PriceTextBox.Text),
                VIN = VinTextBox.Text,
                Color = ColorTextBox.Text,
                FuelType = FuelTextBox.Text,
                Transmission = TransmissionTextBox.Text,
                Mileage = int.Parse(MileageTextBox.Text),
                Status = "Available",
                ImagePath = savedImagePath
            };

            _carService.AddCar(car);

            MessageBox.Show("Автомобіль додано");

            Close();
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
    }
}
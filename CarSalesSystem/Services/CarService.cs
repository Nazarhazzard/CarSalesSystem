using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarSalesSystem.Models;

namespace CarSalesSystem.Services
{
    public class CarService
    {
        private const string CarsFile =
            "Data/cars.json";

        public List<Car> GetAllCars()
        {
            return JsonStorageService
                .Load<List<Car>>(CarsFile)
                ?? new List<Car>();
        }

        public void SaveCars(
            List<Car> cars)
        {
            JsonStorageService.Save(
                CarsFile,
                cars);
        }

        public void AddCar(
            Car car)
        {
            var cars = GetAllCars();

            cars.Add(car);

            SaveCars(cars);
        }

        public void DeleteCar(Guid carId)
        {
            var cars = GetAllCars();

            var car = cars.FirstOrDefault(c => c.Id == carId);

            if (car != null)
            {
                cars.Remove(car);
                SaveCars(cars);
            }
        }

        public void UpdateCars(
            List<Car> cars)
        {
            JsonStorageService.Save(
                CarsFile,
                cars);
        }

        public void UpdateCar(Car updatedCar)
        {
            var cars = GetAllCars();

            int index =
                cars.FindIndex(c => c.Id == updatedCar.Id);

            if (index >= 0)
            {
                cars[index] = updatedCar;
                SaveCars(cars);
            }
        }
    }
}
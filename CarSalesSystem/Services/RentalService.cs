using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarSalesSystem.Models;

namespace CarSalesSystem.Services
{
    public class RentalService
    {
        private const string RentalsFile =
            "Data/rentals.json";

        public List<Rental> GetAllRentals()
        {
            return JsonStorageService
                .Load<List<Rental>>(RentalsFile)
                ?? new List<Rental>();
        }

        public void SaveRentals(
            List<Rental> rentals)
        {
            JsonStorageService.Save(
                RentalsFile,
                rentals);
        }

        public void AddRental(
            Rental rental)
        {
            var rentals =
                GetAllRentals();

            rentals.Add(rental);

            JsonStorageService.Save(
                RentalsFile,
                rentals);
        }
    }
}
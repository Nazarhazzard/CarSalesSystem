using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSalesSystem.Models
{
    public class Car
    {
        public Guid Id { get; set; }

        public string Brand { get; set; } = "";

        public string Model { get; set; } = "";

        public int Year { get; set; }

        public decimal Price { get; set; }

        public string VIN { get; set; } = "";

        public string Color { get; set; } = "";

        public string FuelType { get; set; } = "";

        public string Transmission { get; set; } = "";

        public int Mileage { get; set; }

        public string Status { get; set; } = "Available";

        public string ImagePath { get; set; } = "";
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSalesSystem.Models
{
    public class Rental
    {
        public Guid Id { get; set; }

        public Guid CarId { get; set; }

        public Guid CustomerId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "";

        public string Type { get; set; } = "";
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSalesSystem.Models
{
    public class Order
    {
        public Guid Id { get; set; }

        public string CustomerLogin { get; set; } = "";

        public string CustomerName { get; set; } = "";

        public Guid CustomerId { get; set; }

        public Guid CarId { get; set; }

        public string CarName { get; set; } = "";

        public string Type { get; set; } = "";

        public string Status { get; set; } = "Очікує";

        public DateTime CreatedAt { get; set; }
    }
}
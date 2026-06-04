using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarSalesSystem.Models;

namespace CarSalesSystem.Services
{
    public class OrderService
    {
        private const string OrdersFile =
            "Data/orders.json";

        public List<Order> GetAllOrders()
        {
            return JsonStorageService.Load<List<Order>>(
                OrdersFile)
                ?? new List<Order>();
        }

        public void AddOrder(Order order)
        {
            var orders = GetAllOrders();

            orders.Add(order);

            JsonStorageService.Save(
                OrdersFile,
                orders);
        }

        public void UpdateOrders(
            List<Order> orders)
        {
            JsonStorageService.Save(
                OrdersFile,
                orders);
        }
    }
}
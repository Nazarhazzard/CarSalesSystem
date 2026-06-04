using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CarSalesSystem.Models;

namespace CarSalesSystem.Services
{
    public class CustomerService
    {
        private const string CustomersFile =
            "Data/customers.json";

        public List<Customer> GetAllCustomers()
        {
            return JsonStorageService
                .Load<List<Customer>>(CustomersFile)
                ?? new List<Customer>();
        }

        public void SaveCustomers(
            List<Customer> customers)
        {
            JsonStorageService.Save(
                CustomersFile,
                customers);
        }

        public void AddCustomer(
            Customer customer)
        {
            var customers =
                GetAllCustomers();

            customers.Add(customer);

            SaveCustomers(customers);
        }

        public void DeleteCustomer(
            Guid customerId)
        {
            var customers =
                GetAllCustomers();

            var customer =
                customers.FirstOrDefault(
                    c => c.Id == customerId);

            if (customer != null)
            {
                customers.Remove(customer);
                SaveCustomers(customers);
            }
        }

        public void UpdateCustomer(Customer updatedCustomer)
        {
            var customers = GetAllCustomers();

            int index =
                customers.FindIndex(
                    c => c.Id == updatedCustomer.Id);

            if (index >= 0)
            {
                customers[index] =
                    updatedCustomer;

                SaveCustomers(customers);
            }
        }

        public Customer? GetCustomerByName(
            string fullName)
        {
            return GetAllCustomers()
                .FirstOrDefault(
                    c => c.FullName == fullName);
        }

        public bool ExistsByName(
            string fullName)
        {
            return GetAllCustomers()
                .Any(c => c.FullName == fullName);
        }
    }
}
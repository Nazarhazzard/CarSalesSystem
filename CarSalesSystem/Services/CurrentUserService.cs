using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarSalesSystem.Services
{
    public static class CurrentUserService
    {
        public static string Login { get; set; } = "";

        public static string FullName { get; set; } = "";

        public static string Role { get; set; } = "";

        public static void Clear()
        {
            Login = "";
            FullName = "";
            Role = "";
        }
    }
}
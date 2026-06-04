using BCrypt.Net;
using CarSalesSystem.Models;
using System.Windows;

namespace CarSalesSystem.Services
{
    public class AuthService
    {
        private const string UsersFile = "Data/users.json";

        public User? Login(string login, string password)
        {
            var users =
                JsonStorageService.Load<List<User>>(UsersFile);

            if (users == null)
                return null;

            var user =
                users.FirstOrDefault(u => u.Login == login);

            if (user == null)
                return null;

            bool isValid =
                BCrypt.Net.BCrypt.Verify(
                    password,
                    user.PasswordHash);

            return isValid ? user : null;
        }

        public bool Register(
            string fullName,
            string login,
            string password,
            string role)

        {
            var users =
                JsonStorageService.Load<List<User>>(UsersFile)
                ?? new List<User>();

            if (users.Any(u => u.Login == login))
                return false;

            string passwordHash =
                BCrypt.Net.BCrypt.HashPassword(password);

            users.Add(new User
            {
                Id = Guid.NewGuid(),
                FullName = fullName,
                Login = login,
                PasswordHash = passwordHash,
                Role = role,
                CreatedAt = DateTime.Now
            });

            JsonStorageService.Save(
                UsersFile,
                users);

            return true;
        }

        public bool ChangePassword(
            string login,
            string currentPassword,
            string newPassword)
        {
            var users =
                JsonStorageService.Load<List<User>>(UsersFile);

            if (users == null)
                return false;

            var user =
                users.FirstOrDefault(
                    u => u.Login == login);

            if (user == null)
                return false;

            bool valid =
                BCrypt.Net.BCrypt.Verify(
                    currentPassword,
                    user.PasswordHash);

            if (!valid)
                return false;

            user.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    newPassword);

            JsonStorageService.Save(
                UsersFile,
                users);

            return true;
        }
    }
}
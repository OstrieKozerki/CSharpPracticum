using System;
using PromoAnalyz.Data;
using PromoAnalyz.Models;
using PromoAnalyz.Security;

namespace PromoAnalyz.Services
{
    public class AuthService
    {
        private readonly UserRepository _users = new UserRepository();

        public bool Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                return false;

            var user = _users.GetByLogin(login);
            if (user == null) return false;
            if (user.IsBanned) return false;

            if (!PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
                return false;

            SessionContext.SetUser(user);
            return true;
        }

        public bool Register(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || password == null || password.Length < 6)
                return false;

            if (_users.GetByLogin(login) != null)
                return false;

            var (hash, salt) = PasswordHasher.HashPassword(password);
            _users.CreateUser(login, hash, salt, Role.User);
            return true;
        }

        public void Logout()
        {
            SessionContext.Clear();
        }
    }
}
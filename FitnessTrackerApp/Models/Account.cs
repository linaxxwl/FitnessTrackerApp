using System;

namespace FitnessTrackerApp.Models
{
    public class Account
    {
        public int AccountId { get; set; }

        public string Login { get; set; } = "";

        public string Password { get; set; } = "";

        public string Role { get; set; } = "User";

        // ФИО хранится прямо на аккаунте (для упрощённой регистрации)
        public string FullName { get; set; } = "";

        // Связь с профилем User (для обычного пользователя)
        public int? UserId { get; set; }

        public User? User { get; set; }
    }
}

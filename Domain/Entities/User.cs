using Domain.Common;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml.Linq;

namespace Domain.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public decimal Discount { get; private set; }
        public decimal Balance { get; private set; }
        public Role Role { get; private set; }

        protected User() { }
        public User(string name, string email, string passwordHash, Role role = Role.User)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя пользователя не может быть пустым", nameof(name));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Почта пользователя не может быть пустой", nameof(email));

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Пароль пользователя не может быть пустым", nameof(passwordHash));

            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            PasswordHash = passwordHash;
            Discount = 0m;
            Balance = 0m;
            Role = role;
        }
        public void UpdateProfile(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя пользователя не может быть пустым.", nameof(name));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Почта пользователя не может быть пустой.", nameof(email));

            Name = name;
            Email = email;
        }
        public void SetDiscount(decimal discount)
        {
            if (discount < 0 || discount > 100)
                throw new ArgumentOutOfRangeException(nameof(discount), "Скидка должна быть от 0 до 100%.");

            Discount = discount;
        }
        public void ChangeRole(Role newRole)
        {
            if (Role == newRole)
                return; // Просто ничего не делаем, если роль уже такая же

            Role = newRole;
        }
        public void ChangePassword(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new ArgumentException("Хеш пароля не может быть пустым.", nameof(newPasswordHash));


            PasswordHash = newPasswordHash;
        }
        public void Deposit(decimal amount)
        {
            if(amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сумма пополнения должна быть больше нуля.");

            Balance += amount;
        }
        public void Withdraw(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сумма списания должна быть больше нуля.");

            if (Balance < amount)
                throw new InvalidOperationException("Недостаточно средств на балансе.");

            Balance -= amount;
        }

    }
}

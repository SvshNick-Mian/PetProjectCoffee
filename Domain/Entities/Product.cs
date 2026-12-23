using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public decimal Discount { get; private set; }
        public int QuantityInStock { get; private set; }

        protected Product() { }
        public Product(string name, string description, decimal price, decimal discount, int quantity)
        {
            if(string.IsNullOrWhiteSpace(name)) 
                throw new ArgumentException("Название не может быть пустым", nameof(name));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Описание не может быть пустым", nameof(description));

            if (price <= 0)
                throw new ArgumentException("Цена не может быть отрицательной или равняться нулю", nameof(price));

            if (discount < 0)
                throw new ArgumentException("Скидка не может быть отрицательной", nameof(discount));

            if (quantity < 0)
                throw new ArgumentException("Количество не может быть отрицательным", nameof(discount));

            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            Discount = discount;
            QuantityInStock = quantity;

            UpdateDetails(name, description, price, discount, quantity);
        }
        public void UpdateDetails(string name, string description, decimal price, decimal discount, int quantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название не может быть пустым", nameof(name));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Описание не может быть пустым", nameof(description));

            if (price <= 0)
                throw new ArgumentException("Цена должна быть больше нуля", nameof(price));

            if (discount < 0 || discount > 100)
                throw new ArgumentException("Скидка должна быть от 0 до 100", nameof(discount));

            if (quantity < 0)
                throw new ArgumentException("Количество не может быть отрицательным", nameof(quantity));

            Name = name;
            Description = description;
            Price = price;
            Discount = discount;
            QuantityInStock = quantity;
        }

        public void DecreaseStock(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Количество для списания должно быть больше нуля", nameof(amount));

            if (QuantityInStock < amount)
                throw new InvalidOperationException("Недостаточно товара на складе");

            QuantityInStock -= amount;
        }
        public void IncreaseStock(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Количество для возврата должно быть больше нуля.", nameof(amount));

            QuantityInStock += amount;
        }
    }
}

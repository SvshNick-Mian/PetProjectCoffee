using Domain.Common;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Order : BaseEntity
    {
        private readonly List<OrderItem> _items = [];

        public Guid UserId { get; private set; }
        public User User { get; private set; } = null!;

        public OrderStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? PaidAt { get; private set; }
        public decimal TotalPrice { get; private set; }
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        protected Order() { }

        public Order(Guid userId)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Status = OrderStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public void AddItem(Product product, int quantity)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Нельзя изменять состав заказа после его оплаты или отмены.");

            product.DecreaseStock(quantity);

            var finalPrice = product.Price * (1 - product.Discount / 100m);

            var existingItem = _items.FirstOrDefault(i => i.ProductId == product.Id);
            if (existingItem is not null)
            {
                existingItem.AddQuantity(quantity);
            }
            else
            {
                _items.Add(new OrderItem(product.Id, quantity, finalPrice));
            }

            RecalculateTotal();
        }
        public void Pay(User user)
        {
            if(user.Id != UserId)
                throw new InvalidOperationException("Заказ принадлежит другому пользователю.");

            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException($"Невозможно оплатить заказ в статусе {Status}.");

            if (_items.Count == 0)
                throw new InvalidOperationException("Нельзя оплатить пустой заказ.");

            var finalAmount = Math.Round(TotalPrice * (1 - user.Discount / 100m), 2);


            user.Withdraw(finalAmount);

            TotalPrice = finalAmount;
            Status = OrderStatus.Paid;
            PaidAt = DateTime.UtcNow;
        }
        public void Complete()
        {
            if (Status != OrderStatus.Paid)
                throw new InvalidOperationException("Завершить можно только оплаченный заказ.");

            Status = OrderStatus.Completed;
        }
        public void Cancel(User user, IEnumerable<Product> productsInOrder)
        {
            if (Status is OrderStatus.Completed or OrderStatus.Cancelled)
                throw new InvalidOperationException($"Невозможно отменить заказ в статусе {Status}.");

            // Если клиент уже успел оплатить — возвращаем деньги на баланс
            if (Status == OrderStatus.Paid)
            {
                user.Deposit(TotalPrice);
            }

            // Возвращаем все товары из заказа обратно на склад
            var productMap = productsInOrder.ToDictionary(p => p.Id);
            foreach (var item in _items)
            {
                if (productMap.TryGetValue(item.ProductId, out var product))
                {
                    product.IncreaseStock(item.Quantity);
                }
            }

            Status = OrderStatus.Cancelled;
        }
        private void RecalculateTotal()
        {
            TotalPrice = _items.Sum(i => i.UnitPrice * i.Quantity);
        }
    }
}

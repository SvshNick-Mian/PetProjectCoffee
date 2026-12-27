using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; private set; }
        public Order Order { get; private set; } = null!;
        
        public Guid ProductId {  get; private set; }
        public Product Product { get; private set; } = null!;

        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }

        protected OrderItem() { }

        public OrderItem(Guid productId, int quantity, decimal unitPrice)
        {
            if (quantity <= 0)
                throw new ArgumentException("Количество должно быть больше нуля", nameof(quantity));
            if (unitPrice <= 0)
                throw new ArgumentException("Цена должна быть больше нуля", nameof(unitPrice));

            Id = Guid.NewGuid();
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public void AddQuantity(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Добавляемое количество должно быть больше нуля", nameof(amount));
            Quantity += amount;
        }
    }
}

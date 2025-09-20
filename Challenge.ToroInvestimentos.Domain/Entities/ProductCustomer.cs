using Challenge.ToroInvestimentos.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Domain.Entities
{
    public class ProductCustomer
    {
        public long ProductId { get; private set; }
        public long CustomerId { get; private set; }
        public int Quantity { get; private set; }
        public decimal PriceUnit { get; private set; }
        public OrderStatus Status { get; private set; }
        public DateTime PurchaseDate { get; private set; }

        public ProductCustomer(long productId, long customerId, int quantity, decimal priceUnit)
        {
            if(productId <= 0) throw new ArgumentException("ProductId must be greater than zero.", nameof(productId));
            if(customerId <= 0) throw new ArgumentException("CustomerId must be greater than zero.", nameof(customerId));
            if(quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
            if(priceUnit <= 0) throw new ArgumentException("PriceUnit must be greater than zero.", nameof(priceUnit));

            ProductId = productId;
            CustomerId = customerId;
            Quantity = quantity;
            PriceUnit = priceUnit;
            PurchaseDate = DateTime.UtcNow;
            Status = OrderStatus.Created;
        }

        public ProductCustomer(long productId, long customerId, int quantity, decimal priceUnit, OrderStatus status)
        {
            if (productId <= 0) throw new ArgumentException("ProductId must be greater than zero.", nameof(productId));
            if (customerId <= 0) throw new ArgumentException("CustomerId must be greater than zero.", nameof(customerId));
            if (quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
            if (priceUnit <= 0) throw new ArgumentException("PriceUnit must be greater than zero.", nameof(priceUnit));

            ProductId = productId;
            CustomerId = customerId;
            Quantity = quantity;
            PriceUnit = priceUnit;
            PurchaseDate = DateTime.UtcNow;
            Status = status;
        }

        public void UpdateStatus(OrderStatus newStatus)
        {
            if (!Enum.IsDefined(typeof(OrderStatus), newStatus))
                throw new ArgumentException("Invalid status value.", nameof(newStatus));
            Status = newStatus;
        }
    }
}

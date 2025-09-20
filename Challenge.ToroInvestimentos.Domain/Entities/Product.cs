using Challenge.ToroInvestimentos.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Domain.Entities
{
    public sealed class Product : BaseEntity
    {
        public long ProductId { get; private set; }
        public string Name { get; private set; }
        public decimal PriceUnit { get; private set; }
        public decimal Fee { get; private set; }
        public int QuantityStock { get; private set; }
        public OrderStatus Status { get; private set; }

        private Product() : base()
        {
            ProductId = 0;
            Name = string.Empty;
            PriceUnit = 0.0m;
            Fee = 0.0m;
            QuantityStock = 0;
        }

        public Product(
            long productId,
            string name,
            decimal priceUnit,
            decimal fee,
            int quantityStock) : base()
        {
            if (productId <= 0)
                throw new ArgumentException("ProductId must be greater than zero.", nameof(productId));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));
            if (priceUnit < 0)
                throw new ArgumentException("PriceUnit cannot be negative.", nameof(priceUnit));
            if (fee < 0)
                throw new ArgumentException("Fee cannot be negative.", nameof(fee));
            if (quantityStock < 0)
                throw new ArgumentException("QuantityStock cannot be negative.", nameof(quantityStock));
            ProductId = productId;
            Name = name;
            PriceUnit = priceUnit;
            Fee = fee;
            Status = OrderStatus.Created;
        }

        public Product(
          long productId,
          string name,
          decimal priceUnit,
          decimal fee,
          int quantityStock,
          OrderStatus status) : base()
        {
            if (productId <= 0)
                throw new ArgumentException("ProductId must be greater than zero.", nameof(productId));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or empty.", nameof(name));
            if (priceUnit < 0)
                throw new ArgumentException("PriceUnit cannot be negative.", nameof(priceUnit));
            if (fee < 0)
                throw new ArgumentException("Fee cannot be negative.", nameof(fee));
            if (quantityStock < 0)
                throw new ArgumentException("QuantityStock cannot be negative.", nameof(quantityStock));
            if (!Enum.IsDefined(typeof(OrderStatus), status))
                throw new ArgumentException("Status cannot be reconized.", nameof(status));
            ProductId = productId;
            Name = name;
            PriceUnit = priceUnit;
            Fee = fee;
            QuantityStock = quantityStock;
            Status = status;
        }

        public void DecreaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("O valor solicitado deve ser maior que zero.", nameof(quantity));
            if (quantity > QuantityStock)
                throw new InvalidOperationException("Não existe lastro suficiente.");
            QuantityStock -= quantity;
        }

        public bool CanPurchase(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("O valor solicitado deve ser maior que zero.", nameof(quantity));
            return QuantityStock >= quantity;
        }

        public decimal CalculateTotalPrice(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("O valor solicitado deve ser maior que zero.", nameof(quantity));
            return PriceUnit * quantity;
        }
    }
}

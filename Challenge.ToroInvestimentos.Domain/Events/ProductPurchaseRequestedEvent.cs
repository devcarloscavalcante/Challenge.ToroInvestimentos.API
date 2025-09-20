using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Domain.Events
{
    public record ProductPurchaseRequestedEvent : DomainEvent
    {
        public long CustomerId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }

        public ProductPurchaseRequestedEvent(
            long customerId,
            long productId,
            int quantity)
        {
            CustomerId = customerId;
            ProductId = productId;
            Quantity = quantity;
        }
    }
}

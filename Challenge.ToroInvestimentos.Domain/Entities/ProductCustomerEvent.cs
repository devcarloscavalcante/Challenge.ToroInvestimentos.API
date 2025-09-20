using Challenge.ToroInvestimentos.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Domain.Entities
{
    public class ProductCustomerEvent : BaseEntity
    {
        public long CustomerId { get; private set; }
        public long ProductId { get; private set; }
        public OrderEventType EventType { get; private set; }
        public OrderStatus Status { get; set; }
        public DateTime EventDate { get; private set; }
        public ProductCustomerEvent(long customerId, long productId, OrderStatus? status, OrderEventType? eventType)
        {
            if (customerId <= 0) throw new ArgumentException("CustomerId must be greater than zero.", nameof(customerId));
            if (productId <= 0) throw new ArgumentException("ProductId must be greater than zero.", nameof(productId));

            CustomerId = customerId;
            ProductId = productId;
            EventDate = DateTime.UtcNow;
            Status = status ?? OrderStatus.Created;
            EventType = eventType ?? OrderEventType.Buy;
        }
    }
}

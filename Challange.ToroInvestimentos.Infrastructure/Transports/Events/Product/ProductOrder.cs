using System.Diagnostics.CodeAnalysis;

namespace Challange.ToroInvestimentos.Infrastructure.Transports.Events.Product
{
    [ExcludeFromCodeCoverage]
    public class ProductOrder
    {
        public long CustomerId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
    }
}

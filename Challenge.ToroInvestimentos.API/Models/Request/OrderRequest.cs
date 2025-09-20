using System.Diagnostics.CodeAnalysis;

namespace Challenge.ToroInvestimentos.API.Models.Request
{
    [ExcludeFromCodeCoverage]
    public sealed record OrderRequest
    {
        public long CustomerId { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
    }
}

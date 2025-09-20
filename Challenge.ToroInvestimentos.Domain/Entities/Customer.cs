using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Challenge.ToroInvestimentos.Domain.Entities
{
    public sealed class Customer
    {
        public long CustomerId { get; private set; }
        public decimal Balance { get; set; }

        public Customer(long customerId, decimal balance) : base()
        {
            CustomerId = customerId;
            Balance = balance;
        }

        public void DebitBalance(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than zero.", nameof(amount));
            if (amount > Balance)
                throw new InvalidOperationException("Insufficient balance.");
            Balance -= amount;
        }
    }
}

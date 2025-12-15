using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NganSach.Domain.ValueObjects
{
    public sealed record Money
    {
        public decimal Value { get; private set; }
        // EF Core yêu cầu constructor rỗng
        private Money() { }
        private Money(decimal value)
        {
            Value = value;
        }
        public static Money Create(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Số tiền không được âm.");

            return new Money(amount);
        }

        public static Money operator +(Money a, Money b) => new(a.Value + b.Value);
        public static Money operator -(Money a, Money b)
        {
            if (a.Value < b.Value)
                throw new ArgumentException("Không đủ số dư.");
            return new Money(a.Value - b.Value);
        }
        public override string ToString() => Value.ToString("N0");
    }
}

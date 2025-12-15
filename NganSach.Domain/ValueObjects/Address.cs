using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NganSach.Domain.ValueObjects
{
    public sealed record Address
    {
        public string Value { get; private set; } = string.Empty;

        // EF Core yêu cầu constructor rỗng
        private Address() {
           
        }

        private Address(string value)
        {
            Value = value;
        }

        public static Address Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Địa chỉ không được để trống.");

            return new Address(value.Trim());
        }

        public override string ToString() => Value;
    }
}

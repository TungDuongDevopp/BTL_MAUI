using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NganSach.Domain.ValueObjects
{
    public sealed record PhoneNumber
    {
        public string Value { get; private set; } = string.Empty;
        private PhoneNumber() {
            
        }

        private PhoneNumber(string value) => Value = value;

        public static PhoneNumber Create(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Số điện thoại trống.");

            input = new string(input.Where(char.IsDigit).ToArray());

            if (input.Length < 9 || input.Length > 11)
                throw new ArgumentException("Số điện thoại phải từ 9–11 số.");

            return new PhoneNumber(input);
        }

        public override string ToString() => Value;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NganSach.Domain.ValueObjects
{
    public sealed record FullName
    {
        public string Value { get; private set; } = string.Empty;

        private FullName() {
           
        }

        private FullName(string value) => Value = value;

        public static FullName Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Họ tên không được trống.");

            name = name.Trim();

            if (name.Length > 100)
                throw new ArgumentException("Họ tên quá dài (max 100).");

            return new FullName(name);
        }

        public override string ToString() => Value;
    }
}

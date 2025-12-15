using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NganSach.Domain.ValueObjects
{
    public sealed record Description
    {
        public string? Value { get; private set; }

        // EF Core yêu cầu constructor rỗng
        private Description() { }

        private Description(string? value)
        {
            Value = value;
        }

        public static Description Create(string? desc)
        {
            if (desc != null && desc.Length > 200)
                throw new ArgumentException("Mô tả tối đa 200 ký tự.");

            return new Description(desc?.Trim());
        }

        public override string ToString() => Value ?? "";
    }
}

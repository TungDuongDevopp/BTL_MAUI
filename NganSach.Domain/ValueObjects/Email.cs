using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NganSach.Domain.ValueObjects
{
    public sealed record Email
    {
        public string Value { get; private set; } = string.Empty;

        // EF Core cần constructor rỗng
        private Email() {

           
        }

        private Email(string value)
        {
            Value = value;
        }

        public static Email Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email không được để trống.");

            email = email.Trim().ToLower();

            // Check email đơn giản, nếu muốn mình có thể viết regex chuẩn RFC 5322
            if (!email.Contains('@') || email.Length < 5)
                throw new ArgumentException("Email không hợp lệ.");

            return new Email(email);
        }

        public override string ToString() => Value;
    }
}
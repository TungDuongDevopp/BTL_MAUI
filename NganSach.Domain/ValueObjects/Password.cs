using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace NganSach.Domain.ValueObjects
{
    public sealed record Password
    {
        public string Value { get; private set; } = string.Empty;

        private Password() { }
        private Password(string value) => Value = value;

        public static Password Create(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Mật khẩu không được bỏ trống.");

            if (password.Length < 6)
                throw new ArgumentException("Mật khẩu phải >= 6 ký tự.");

            if (password.Contains(" "))
                throw new ArgumentException("Mật khẩu không được chứa khoảng trắng.");

            return new Password(password);
        }

        public override string ToString() => Value;
    }
}

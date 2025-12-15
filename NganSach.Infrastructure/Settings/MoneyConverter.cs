using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NganSach.Domain.ValueObjects
{
    public class MoneyConverter : ValueConverter<Money, decimal>
    {
        public MoneyConverter()
            : base(
                v => v.Value,
                v => Money.Create(v))
        {
        }
    }
}

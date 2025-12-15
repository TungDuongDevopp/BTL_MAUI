using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NganSach.Infrastructure.Settings
{

        public class DatabaseSettings
        {
            public string ConnectionString { get; set; } = string.Empty;
            public int CommandTimeout { get; set; }
            public bool EnableSensitiveLogging { get; set; }
        }
    
}

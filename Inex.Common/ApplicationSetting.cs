using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Common
{
    public static class ApplicationSetting
    {
        public static string ConnectionString { get; set; }
        public static long StoreId { get; set; }
        public static long UserId { get; set; }
        public static bool isAdmin { get; set; }
        public static string SystemName { get { return Environment.MachineName; } }
    }
}

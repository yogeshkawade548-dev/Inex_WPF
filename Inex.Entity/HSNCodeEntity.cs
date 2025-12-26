using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity
{
    public class HSNCodeEntity
    {
       public int HSNCodeId { get; set; }
        public string HSNCode { get; set; }
        public string HSNDescription { get; set; }
        public string GSTPercent { get; set; }
        public string HSNStatus { get; set; }
    }
}

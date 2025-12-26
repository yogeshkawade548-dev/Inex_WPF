using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity.Indent
{
    public class IndentView
    {
        public long IndentQty { get; set; }
        public String GridRemark { get; set; }
        public int ItemId { get; set; }
        public String IndentNo { get; set; }
        public String StoreName { get; set; }
        public long IndentId { get; set; }
        public long ReqdQty { get; set; }
        public bool IsApproved { get; set; }
    }
}

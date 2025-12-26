using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity.Indent
{
    public class IndentItemDetailEntity
    {
        public Int64? IndentDetailId { get; set; }
        public Int64? IndentId { get; set; }
        public int ItemId { get; set; }
        public Int64? ReqdQty { get; set; }
        public Int64? PendQty { get; set; }
        public Int64? IssuedQty { get; set; }
        public Int64? PendIssueQtyForPO { get; set; }
        public Int64? PendIssueQtyForRequsn { get; set; }
        public decimal? Rate { get; set; }
        public decimal? TotalCost { get; set; }
        public string Remark { get; set; }
        public string ItemName { get; set; }
        public Int64? FStoreId { get; set; }
        public Int64? TStoreId { get; set; }
        public Int64? BalQty { get; set; }

     
    }
   
}

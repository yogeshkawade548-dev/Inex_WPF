using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity
{
    public class SearchItemList
    {
        public int ItemId { get; set; }
        public string Code { get; set; }
        public string ItemName { get; set; }
        public long? ConversionFactor { get; set; }
        public decimal? GSTPercent { get; set; }
        public decimal PurchaseRate { get; set; }
        public long? UOMCode { get; set; }
        public string UOM { get; set; }
        public float? BalanceQty { get; set; }
        public decimal? OrderedQuantity { get; set; }
        public decimal MRP { get; set; }
        public string HSNCode { get; set; }



    }
}

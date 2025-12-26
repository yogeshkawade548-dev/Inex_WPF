using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity
{
    public class PODetails
    {
        public Int64 PODetailID { get; set; }
        public Int64? POId { get; set; }
        public Int64 ItemId { get; set; }
        public string ItemName { get; set; }

        [Range(0.10, long.MaxValue, ErrorMessage = "Please enter a value bigger than {1}")]
        public Int64 POQuantity { get; set; }
        public Int64? RecievedQuantity { get; set; }
        public string UOM { get; set; }
        public Int64? UOMCode { get; set; }

        [Range(0.10, Double.MaxValue, ErrorMessage = "Please enter a value bigger than {1}")]
        public decimal PurRate { get; set; }


        [Range(0.10, long.MaxValue, ErrorMessage = "Please enter a value bigger than {1}")]
        public decimal MRP { get; set; }

        public decimal DiscountInPer { get; set; }

        public decimal DiscountAmt { get; set; }

        public decimal? NetAmt { get; set; }

        public decimal? GSTInPer { get; set; }

        public decimal? GSTAmt { get; set; }
        public string Remark { get; set; }
        [Range(0.10, long.MaxValue, ErrorMessage = "Please enter a value bigger than {1}")]
        [Required(ErrorMessage = "MRP is required")]
        public decimal? TotalAmt { get; set; }

        public decimal? GRNAvgPurchaseRate { get; set; }
        public decimal? GRNNetAmount { get; set; }
        public decimal GRNItemTotalAmount { get; set; }
        public decimal? GRNGSTAmount { get; set; }
        public decimal? GRNDiscountAmount { get; set; }
        [Required(ErrorMessage = "Conversion Factor is required")]
        public long ConversionFactor { get; set; }
        public string HSNCode { get; set; }
     
    }
}

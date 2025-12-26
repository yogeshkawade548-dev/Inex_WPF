using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity.ViewModel
{
     public class Practice
    {
        public int StoreId { get; set; }
        public string StoreName { get; set; }

        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        public int ItemTypeId { get; set; }
        public string ItemTypeName { get; set; }

        public int PayModeId { get; set; }
        public string ModeOfPayment { get; set; }

        public int Id { get; set; }
        public string TermsOfPayment { get; set; }

        
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string PurchaseRate { get; set; }
        public string GST { get; set; }
        public int UOMId { get; set; }
        public string UOMName { get; set; }

    }
}

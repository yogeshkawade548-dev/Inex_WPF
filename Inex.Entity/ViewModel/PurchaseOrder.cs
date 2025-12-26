using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity.ViewModel
{
    public class PurchaseOrder
    {
        [Required(ErrorMessage = "Store Name is required")]
        public int StoreId { get; set; }
        public string StoreName { get; set; }

        [Required(ErrorMessage = "Supplier Name is required")]
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        [Required(ErrorMessage = "Item Name is required")]
        public int ItemTypeId { get; set; }
        public string ItemTypeName { get; set; }

        [Required(ErrorMessage = "Mode of payment is required")]
        public int PayModeId { get; set; }
        public string ModeOfPayment { get; set; }

        [Required(ErrorMessage = "Terms of payment is required")]
        public int Id { get; set; }
        public string TermsOfPayment { get; set; }

        [Required(ErrorMessage = "Item List is required")]
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string PurchaseRate { get; set; }
        public string GST { get; set; }
        public int UOMId { get; set; }
        public string UOMName { get; set; }

        [Required(ErrorMessage = "HSN Code is required")]
        public int HSNCodeId { get; set; }
        public string HSNCode { get; set; }
    }
}

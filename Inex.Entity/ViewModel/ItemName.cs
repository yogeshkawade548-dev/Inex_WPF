using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Inex.Entity.ViewModel
{
    public class ItemName
    {
        [Required(ErrorMessage = "Type Name is required")]
        public int ItemTypeId { get; set; }
        public string ItemTypeName { get; set; }

        [Required(ErrorMessage = "Class Name is required")]
        public int ClassTypeId { get; set; }
        public string ClassName { get; set; }

        [Required(ErrorMessage = "Ctegory Name is required")]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }

        [Required(ErrorMessage = "Company Name is required")]
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Supplier Name is required")]
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }

        [Required(ErrorMessage = "UOM Name is required")]
        public int UOMId { get; set; }
        public string UOMName { get; set; }

        [Required(ErrorMessage = "Generic Name is required")]
        public int GenericId { get; set; }
        public string GenericName { get; set; }

        [Required(ErrorMessage = "HSN Code is required")]
        public int HSNCodeId { get; set; }
        public string HSNCode { get; set; }
    }
}

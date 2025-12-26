using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity.ViewModel
{
    public class ItemCategoryName
    {
        [Required(ErrorMessage = "Category Name is required")]
       
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}

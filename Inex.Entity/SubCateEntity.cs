using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity
{
     public class SubCateEntity
    {
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public string SubCategoryStatus { get; set; }
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
    }
}

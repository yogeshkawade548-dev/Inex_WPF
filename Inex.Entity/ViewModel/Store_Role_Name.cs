using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity.ViewModel
{
    public class Store_Role_Name
    {
        [Required(ErrorMessage = "Store Name is required")]
        public int StoreId { get; set; }
        public string StoreName { get; set; }

        [Required(ErrorMessage = "Role Name is required")]
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}

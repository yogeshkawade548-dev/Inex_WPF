using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity
{
    public class UserEntity
    {
    public int UserId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string LoginName { get; set; }
      public string Password { get; set; }
        public int StoreId { get; set; }
        public int RoleId { get; set; }

        public string StoreName { get; set; }
        public string RoleName { get; set; }
        

    }
}
 

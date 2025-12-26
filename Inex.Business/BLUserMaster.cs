using Inex.Common;
using Inex.Entity;
using Inex.Entity.ViewModel;
using Inex.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Business
{
    public class BLUserMaster
    {
        UserRepository user = new UserRepository();

        public string AddUser(UserEntity userEntity)
        {
            return user.AddUser(userEntity);
        }

        public List<UserEntity> ShowUserDetails(UserEntity userEntity)
        {
            return user.ShowUserDetails(userEntity, ActionFlag.ShowDetails);
        }
        public string UpdateUser(UserEntity userEntity)
        {
            return user.UpdateUser(userEntity,ActionFlag.Update);
        }


        public List<Store_Role_Name> GetStoreName()
        {
            return user.GetStoreName();
        }

        public List<Store_Role_Name> GetRoleName()
        {
            return user.GetRoleName();
        }
    }
}

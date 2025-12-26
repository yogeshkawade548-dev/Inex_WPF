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
    public class BLItemMaster
    {
        ItemRepository item = new ItemRepository();

        public string AddItem(ItemEntity itemEntity)
        {
            return item.AddItem(itemEntity);
        }

        public List<ItemName> GetItemTypeName()
        {
            return item.GetItemTypeName();
        }

        public List<ItemName> GetClassName()
        {
            return item.GetClassName();
        }

        public List<ItemName> GetCategoryName()
        {
            return item.GetCategoryName();
        }

        public List<ItemName> GetCompanyName()
        {
            return item.GetCompanyName();
        }

        public List<ItemName> GetSupplierName()
        {
            return item.GetSupplierName();
        }

        public List<ItemName> GetUOMName()
        {
            return item.GetUOMName();
        }

        public List<ItemName> GetGenericName()
        {
            return item.GetGenericName();
        }

        public List<ItemName> GetHSNCode()
        {
            return item.GetHSNCode();
        }

        public List<ItemEntity> GetItemList()
        {
            return item.GetItemList();
        }
    }
}

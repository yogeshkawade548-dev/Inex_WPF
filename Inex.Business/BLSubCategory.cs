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
    public class BLSubCategory
    {
        SubCategoryRepository subCategory = new SubCategoryRepository();
        public string AddSubCategory(SubCateEntity subcateEntity)
        {
            return subCategory.AddSubCategory(subcateEntity, ActionFlag.Add);
        }

        public List<SubCateEntity> ShowSubCategoryDetails(SubCateEntity subcateEntity)
        {
            return subCategory.ShowSubCategoryDetails(subcateEntity, ActionFlag.ShowDetails);
        }
        public string UpdateSubCategory(SubCateEntity subcateEntity)
        {
            return subCategory.UpdateSubCategory(subcateEntity, ActionFlag.Update);
        }

        public long DeleteSubCategory(int Id)
        {
            return subCategory.DeleteSubCategory(Id, ActionFlag.Delete);
        }


        public List<ItemCategoryName> GetItemCategoryName()
        {
            return subCategory.GetItemCategoryName();
        }
    }
}

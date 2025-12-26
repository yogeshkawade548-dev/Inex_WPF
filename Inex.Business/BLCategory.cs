using Inex.Common;
using Inex.Entity;
using Inex.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Business
{
    public class BLCategory
    {
        CategoryRepository category = new CategoryRepository();
        public string AddUpdateCategory(CategoryEntity cateEntity)
        {
            return category.AddUpdateCategory(cateEntity, ActionFlag.Add);
        }
         
        public string UpdateCategory(CategoryEntity cateEntity)
        {
            return category.UpdateCategory(cateEntity);
        }

      public List<CategoryEntity> GetCategoryDetails(CategoryEntity cateEntity)
        {
            return category.ShowCateDetails(cateEntity);
        }

        public long DeleteCategory(int Id)
        {
            return category.DeleteCategory(Id);
        }
    }
}

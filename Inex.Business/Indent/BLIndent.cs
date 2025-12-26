using Inex.Common;
using Inex.Entity.Indent;
using Inex.Repository.Indent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Business.Indent
{
    public class BLIndent
    {
        IndentRepository purchase = new IndentRepository();
        public List<IndentItemEntity> GetFromStoreName()
        {
            return purchase.GetFromStoreName();
        }

        public List<IndentItemEntity> GetItemName()
        {
            return purchase.GetItemName();
        }

        public string InsertIndentItemBL(IndentItemEntity objindentItemEntity, List<IndentItemDetailEntity> objIndentItemDetailEntity, ActionFlag flag = ActionFlag.Add)
        {
            return purchase.InsertIndentItemRepository(objindentItemEntity, objIndentItemDetailEntity, flag);
        }

        public List<IndentItemEntity> GetItemHeader(IndentItemEntity objIndentHeader)
        {
            return purchase.GetItemHeader(objIndentHeader);
        }

		public string ApproveRejectIndent(IndentItemEntity objindentEntity)
		{
			return purchase.ApproveRejectIndent(objindentEntity);
		}






		public string UpdateIndentItemBL(IndentItemEntity objindentItemEntity, List<IndentItemDetailEntity> objIndentItemDetailEntity, ActionFlag flag = ActionFlag.Update)
        {
            return purchase.UpdateIndentItemRepository(objindentItemEntity, objIndentItemDetailEntity, flag);
        }

		public List<IndentItemDetailEntity> GetIndentItemDetails(IndentItemEntity objindentItemEntity)
		{
			return purchase.GetIndentItemDetailRepository(objindentItemEntity);
		}
		public List<IndentView> GetIndentForIssueToDeptBL(IndentItemEntity objindentItemEntity)
		{
			return purchase.GetIndentForIssueToDeptRep(objindentItemEntity);
		}
		public string AutoGenerateIndentNoBL(IndentItemEntity indentItemEntity)
		{
			return purchase.AutoGenerateIndentNoRepository(indentItemEntity);
		}

	}
}

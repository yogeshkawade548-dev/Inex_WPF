using Inex.Common;
using Inex.Entity;
using Inex.Entity.Model;
using Inex.Entity.ViewModel;
using Inex.Repository.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Business.Inventory
{
    public class BLPurchaseOrder
    {
        PurchaseOrderRepository purchase = new PurchaseOrderRepository();
        public List<PurchaseOrder> GetStoreName()
        {
            return purchase.GetStoreName();
        }

        public List<PurchaseOrder> GetSupplierName()
        {
            return purchase.GetSupplierName();
        }
        public List<PurchaseOrder> GetItemTypeName()
        {
            return purchase.GetItemTypeName();
        }
        public List<PurchaseOrder> GetModeOfPayment()
        {
            return purchase.GetModeOfPayment();
        }
        public List<PurchaseOrder> GetTermsOfPayment()
        {
            return purchase.GetTermsOfPayment();
        }


        public List<PurchaseOrderEntity> GetItemName(string ItemName)
        {
            return purchase.GetItemName();
        }


        public ReturnResult AddUpdatePurchaseOrder(PurchaseOrderEntity poEntity, List<PODetails> lstItem, ActionFlag flag = ActionFlag.Add)
        {
            return purchase.AddUpdatePurchaseOrder(poEntity, lstItem, flag);
        }

        public PurchaseOrderEntity GetItemById(long ItemId)
        {
            return purchase.GetItemById(ItemId);
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inex.Entity;
using Inex.Entity.ViewModel;
using Inex.Repository;
namespace Inex.Business
{
    public  class BLPractice
    {
        PracticeRepository practice = new PracticeRepository();
        public List<Practice> GetStoreName()
        {
            return practice.GetStoreName();
        }
        public List<Practice> GetSupplierName()
        {
            return practice.GetSupplierName();
        }
        public List<Practice> GetItemTypeName()
        {
            return practice.GetItemTypeName();
        }
        public List<Practice> GetModeOfPayment()
        {
            return practice.GetModeOfPayment();
        }
        public List<Practice> GetTermsOfPayment()
        {
            return practice.GetTermsOfPayment();
        }

        public List<Practice> GetItemNameList(string ItemName)
        {
            return practice.GetItemNameList(ItemName);
        }

        public PurchaseOrderEntity GetItemById(long ItemId)
        {
            return practice.GetItemById(ItemId);
        }
    }
}

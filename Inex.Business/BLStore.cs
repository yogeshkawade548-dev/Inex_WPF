using Inex.Entity;
using Inex.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Business
{
    public class BLStore
    {
        StoreRepository store = new StoreRepository();

        public string AddStore(StoreEntity storeEntity)
        {
            return store.AddStore(storeEntity);
        }

        public string UpdateStore(StoreEntity storeEntity)
        {
            return store.UpdateStore(storeEntity);
        }

        public List<StoreEntity> ShowStoreDetails(StoreEntity storeEntity)
        {
            return store.ShowStoreDetails(storeEntity);
        }

        public long DeleteCompany(int Id)
        {
            return store.DeleteCompany(Id);
        }

        public List<StoreEntity> GetStoreList()
        {
            return store.GetStoreList();
        }

        public List<StoreEntity> GetStoreForCombo(long StoreId)
        {
            return store.GetStoreForComboRepository(StoreId);
        }
    }
}

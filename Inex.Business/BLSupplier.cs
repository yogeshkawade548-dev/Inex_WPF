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
    public class BLSupplier
    {
        SupplierRepository supplier = new SupplierRepository();

        public string AddSupplier(SupplierEntity supplierEntity)
        {
            return supplier.AddSupplier(supplierEntity);
        }
        public List<SupplierEntity> ShowSupplierDetails(SupplierEntity supplierEntity)
        {
            return supplier.ShowSupplierDetails(supplierEntity, ActionFlag.ShowDetails);
        }
        public long DeleteSupplier(int Id)
        {
            return supplier.DeleteSupplier(Id,ActionFlag.Delete);
        }

        public string UpdateSupplier(SupplierEntity supplierEntity)
        {
            return supplier.UpdateSupplier(supplierEntity,ActionFlag.Update);
        }
    }
}

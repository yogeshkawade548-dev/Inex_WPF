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
    public  class BLGeneric
    {
        GenericRepository generic = new GenericRepository();
        public string AddUpdateGeneric(GenericEntity genericEntity)
        {
            return generic.AddUpdateGeneric(genericEntity, ActionFlag.Add);
        }

        public List<GenericEntity> ShowGenericDetails(GenericEntity genericEntity)
        {
            return generic.ShowGenericDetails(genericEntity);
        }

        public long DeleteGeneric(int Id)
        {
            return generic.DeleteGeneric(Id);
        }
        public string UpdateGeneric(GenericEntity genericEntity)
        {
            return generic.UpdateGeneric(genericEntity);
        }

    }
}

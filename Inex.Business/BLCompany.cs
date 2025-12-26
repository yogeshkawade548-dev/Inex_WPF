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
    public class BLCompany
    {
        CompanyRepository Company = new CompanyRepository();

        public string AddCompany(CompanyEntity compEntity)
        {
            return Company.AddCompany(compEntity, ActionFlag.Add);
        }

        public string UpdateCompany(CompanyEntity compEntity)
        {
            return Company.UpdateCompany(compEntity,ActionFlag.Update);
        }

        public List<CompanyEntity> ShowCompDetails(CompanyEntity compEntity)
        {
            return Company.ShowCompDetails(compEntity);
        }

        public long DeleteCompany(int Id)
        {
            return Company.DeleteCompany(Id);
        }

    }

}

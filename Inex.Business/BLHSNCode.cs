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
    public class BLHSNCode
    {
        HSNRepository hsncode = new HSNRepository();
        public string AddHSNCode(HSNCodeEntity hsnEntity)
        {
            return hsncode.AddHSNCode(hsnEntity, ActionFlag.Add);
        }
        public List<HSNCodeEntity> ShowHSNDetails(HSNCodeEntity hsnEntity)
        {
            return hsncode.ShowHSNDetails(hsnEntity);
        }

        public string UpdateHSNCode(HSNCodeEntity hsnEntity)
        {
            return hsncode.UpdateHSNCode(hsnEntity);
        }
        public long DeleteHSN(int Id)
        {
            return hsncode.DeleteHSN(Id);
        }
    }
}

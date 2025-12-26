using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity
{
    public class ItemEntity
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string PurchaseRate { get; set; }
        public string ShortName { get; set; }
        public int ItemTypeId { get; set; }
        public int ClassTypeId { get; set; }
        public int CategoryId { get; set; }
        public int CompanyId { get; set; }
        public int SupplierId { get; set; }
        public int UOMId { get; set; }
        public int GenericId { get; set; }
        public int HSNCodeId { get; set; }
        public string GST { get; set; }
        public string ConvFactor { get; set; }
        public bool Inclusive { get; set; }
        public bool IsScheduleH1 { get; set; }
        public bool BatchesRequired { get; set; }
        public bool Narcotic { get; set; }
    }
}

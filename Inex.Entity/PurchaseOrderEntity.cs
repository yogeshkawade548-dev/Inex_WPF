using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity
{
    public class PurchaseOrderEntity
    {
       public Int64 POId {get;set;}
       public int StoreId {get;set;}
       public int SupplierId {get;set;}
       public int ItemTypeId {get;set;}
       public int PayModeId {get;set;}
       public int Id {get;set;}
       public string TaxNature {get;set;}
       public string POType {get;set;}
       public int ItemId {get;set;}
       public Int64 POQuantity {get;set;}
       public int HSNCodeId {get;set;}
       public decimal PurRate {get;set;}
       public decimal? TotalAmt {get;set;}
       public decimal? DiscountInPer {get;set;}
       public decimal DiscountAmt {get;set;}
       public decimal? GSTInPer {get;set;}
       public decimal? GSTAmt {get;set;}
       public decimal? NetAmt {get;set;}
       public decimal? TotalDiscount {get;set;}
       public decimal? TotalGST {get;set;}
       public decimal? RoundOffNetAmt { get;set;}

        public string StoreName { get; set; }
        public string SupplierName { get; set; }
        public string ItemTypeName { get; set; }
        public string ModeOfPayment { get; set; }
        public string TermsOfPayment { get; set; }
        public string ItemName { get; set; }
        public string HSNCode { get; set; }
        public string UOMName { get; set; }

        public string PurchaseRate { get; set; }
        public decimal? GST { get; set; }
        public int UOMId { get; set; }


    }
}

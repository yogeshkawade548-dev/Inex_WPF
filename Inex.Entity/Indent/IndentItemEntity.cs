using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Entity.Indent
{
    public class IndentItemEntity
    {
        //Indent Item Header Table Entities

        public Int64? IndentId { get; set; }
        public int StoreId { get; set; }
        public int ToStoreId { get; set; }
        public Int64? IpdNo { get; set; }
        public Int64? DrId { get; set; }
        public Int64? AddedBy { get; set; }
        public Int64? UpdatedBy { get; set; }
        public Int64? ApprovedBy { get; set; }
        //public Int64? AdmissionId { get; set; }
        public Int64? AuthorisedBy { get; set; }
 
        public decimal? TotalValue { get; set; }
        public string IndentNo { get; set; }
        public string Remark { get; set; }
        public string ApprovedDate { get; set; }
        public string ComputerName { get; set; }
        public string AmmendmentNo { get; set; }
   
        public Boolean IsUrgent { get; set; }
        public Boolean Closed { get; set; }
        public Boolean ClosedOnIssue { get; set; }
        public Boolean IsCancelled { get; set; }
        public Boolean IsForcefullyClosed { get; set; }
        public Boolean IsApproved { get; set; }
        public Boolean isPrinted { get; set; }
        public Boolean ClosedOnIssueForPO { get; set; }
        public Boolean ClosedOnIssueForRequsion { get; set; }
        public Boolean IsOld { get; set; }
     
        public DateTime? Date { get; set; }
        public DateTime? Time { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? Todate { get; set; }
        public DateTime? AmmendmentDate { get; set; }

        public string StoreName { get; set; }
        public string ItemName { get; set; }
      
    }
}

using Dapper;
using Inex.Common;
using Inex.Entity;
using Inex.Entity.Model;
using Inex.Entity.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Repository.Inventory
{
    public class PurchaseOrderRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public PurchaseOrderRepository()
        {
            dbConnection = base.GetConnection();
        }

        public List<PurchaseOrder> GetStoreName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "StoreName");
                List<PurchaseOrder> lstSubcategory = SqlMapper.Query<PurchaseOrder>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<PurchaseOrder>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }

        public List<PurchaseOrder> GetSupplierName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "SupplierName");
                List<PurchaseOrder> lstSubcategory = SqlMapper.Query<PurchaseOrder>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<PurchaseOrder>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }


        public List<PurchaseOrder> GetItemTypeName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ItemTypeName");
                List<PurchaseOrder> lstSubcategory = SqlMapper.Query<PurchaseOrder>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<PurchaseOrder>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }

        public List<PurchaseOrder> GetModeOfPayment()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ModeOfPayment");
                List<PurchaseOrder> lstSubcategory = SqlMapper.Query<PurchaseOrder>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<PurchaseOrder>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }

        public List<PurchaseOrder> GetTermsOfPayment()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "TermsOfPayment");
                List<PurchaseOrder> lstSubcategory = SqlMapper.Query<PurchaseOrder>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<PurchaseOrder>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }


        public List<PurchaseOrderEntity> GetItemName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ItemName");
                List<PurchaseOrderEntity> lstSubcategory = SqlMapper.Query<PurchaseOrderEntity>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<PurchaseOrderEntity>();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }


        public ReturnResult AddUpdatePurchaseOrder(PurchaseOrderEntity poEntity, List<PODetails> lstItem, ActionFlag flag)
        {
            try
            {
                DynamicParameters param = new DynamicParameters(poEntity);
                param.Add("@Action", flag.ToString());
                DataTable purchaseDetailsTable = new ListConverter().ToDataTable<PODetails>(lstItem);
                purchaseDetailsTable.SetTypeName("PODetails");
                param.Add("@poDetails", purchaseDetailsTable.AsTableValuedParameter("PODetails"));
                ReturnResult returnResult = SqlMapper.Query<ReturnResult>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).First();
                return returnResult;

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }




        public PurchaseOrderEntity GetItemById(long ItemId)
        {
            try
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ItemName");
                param.Add("@ItemId", ItemId);
                List<PurchaseOrderEntity> Result = SqlMapper.Query<PurchaseOrderEntity>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();

                if (Result.Count > 0)
                {
                    return Result.First();
                }
                else
                {
                    return new PurchaseOrderEntity();
                }

            }
            catch (Exception ex)
            {
                return new PurchaseOrderEntity();
            }
            finally
            {
                base.CloseConnection();
            }
        }

    }
}

using Dapper;
using Inex.Entity;
using Inex.Entity.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Repository
{
    public class PracticeRepository : DBFactory
    {
        DynamicParameters param = new DynamicParameters();
        public IDbConnection dbConnection;
        public PracticeRepository()
        {
            dbConnection = base.GetConnection();
        }
        public List<Practice> GetStoreName()
        {
            try
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "StoreName");
                List<Practice> listStoreName = SqlMapper.Query<Practice>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (listStoreName.Count > 0)
                {
                    return listStoreName;
                }
                else
                {
                    return new List<Practice>();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }

        public List<Practice> GetSupplierName()
        {
            try
            {
                param.Add("@Action", "SupplierName");
                List<Practice> listSupplierName = SqlMapper.Query<Practice>(dbConnection,"SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (listSupplierName.Count > 0)
                {
                    return listSupplierName;
                }
                else
                {
                    return new List<Practice>();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }
        public List<Practice> GetItemTypeName()
        {
            try
            {
                param.Add("@Action", "ItemTypeName");
                List<Practice> listItemTypeName = SqlMapper.Query<Practice>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (listItemTypeName.Count > 0)
                {
                    return listItemTypeName;
                }
                else
                {
                    return new List<Practice>();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }
        public List<Practice> GetModeOfPayment()
        {
            try
            {
                param.Add("@Action", "ModeOfPayment");
                List<Practice> listModeOfPayment = SqlMapper.Query<Practice>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (listModeOfPayment.Count > 0)
                {
                    return listModeOfPayment;
                }
                else
                {
                    return new List<Practice>();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }
        public List<Practice> GetTermsOfPayment()
        {
            try
            {
                param.Add("@Action", "TermsOfPayment");
                List<Practice> listTermsOfPayment = SqlMapper.Query<Practice>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (listTermsOfPayment.Count > 0)
                {
                    return listTermsOfPayment;
                }
                else
                {
                    return new List<Practice>();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            finally
            {
                base.CloseConnection();
            }
        }

        public List<Practice> GetItemNameList(string ItemName)
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ItemName");
                List<Practice> listItemName = SqlMapper.Query<Practice>(dbConnection, "SP_PurchaseOrder", param, commandType: CommandType.StoredProcedure).ToList();
                if (listItemName.Count > 0)
                {
                    return listItemName;
                }
                else
                {
                    return new List<Practice>();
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

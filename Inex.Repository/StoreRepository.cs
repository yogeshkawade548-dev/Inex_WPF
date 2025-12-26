using Dapper;
using Inex.Common;
using Inex.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Repository
{
    public class StoreRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public StoreRepository()
        {
            dbConnection = base.GetConnection();
        }

        public string AddStore(StoreEntity storeEntity)
        {
            try
            {

                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(storeEntity);
                param.Add("@Action", "Add");
                List<StoreEntity> result = SqlMapper.Query<StoreEntity>(dbConnection, "SP_StoreMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();

                string res = Convert.ToString(result);
                return res;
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


        public List<StoreEntity> ShowStoreDetails(StoreEntity storeEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ShowDetails");
                param.Add("@StoreName", storeEntity.StoreName);
                param.Add("@StoreDescription", storeEntity.StoreDescription);
                param.Add("@StoreStatus", storeEntity.StoreStatus);
                List<StoreEntity> result = SqlMapper.Query<StoreEntity>(dbConnection, "SP_StoreMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();
                return result;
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


        public string UpdateStore(StoreEntity storeEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(storeEntity);
                param.Add("@Action", "Update");
                List<StoreEntity> result = SqlMapper.Query<StoreEntity>(dbConnection, "SP_StoreMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();
                string compResult = Convert.ToString(result);
                return compResult;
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


        public long DeleteCompany(int Id)
        {
            string flags = string.Empty;
            long result = -1;
            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", "Delete");
            param.Add("@StoreId", Id);
            param.Add("@StoreName", "");
            param.Add("@StoreDescription", "");
            param.Add("@StoreStatus", "");
            result = SqlMapper.Query<long>(dbConnection, "SP_StoreMaster", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            return result;
        }



        public List<StoreEntity> GetStoreList()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", ActionFlag.Display.ToString());
                List<StoreEntity> Result = SqlMapper.Query<StoreEntity>(dbConnection, "SP_StoreMaster", param, commandType: CommandType.StoredProcedure).ToList();

                if (Result.Count > 0)
                {
                    return Result;
                }
                else
                {
                    return new List<StoreEntity>();
                }

            }
            catch (Exception ex)
            {
                //ErrorLogger.WriteError("StoreMasterRepositoty", "GetStoreList", new List<object>() { }, ex);
                return new List<StoreEntity>();
            }
            finally
            {
                base.CloseConnection();
            }
        }


        public List<StoreEntity> GetStoreForComboRepository(long StoreId)
        {
            try
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "BindCombo".ToString());
                param.Add("@StoreId", StoreId);
                List<StoreEntity> Result = SqlMapper.Query<StoreEntity>(dbConnection, "SP_StoreMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (Result.Count > 0)
                {
                    return Result;
                }
                else
                {
                    return new List<StoreEntity>();
                }
            }
            catch (Exception ex)
            {
              //  ErrorLogger.WriteError("StoreMasterRepositoty", "GetStoreForComboRepository", new List<object>() { }, ex);
                return new List<StoreEntity>();
            }
            finally
            {
                base.CloseConnection();
            }
        }

    }
}

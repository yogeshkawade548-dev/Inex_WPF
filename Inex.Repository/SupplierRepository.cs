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
    public class SupplierRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public SupplierRepository()
        {
            dbConnection = base.GetConnection();
        }

        public string AddSupplier(SupplierEntity supplierEntity)
        {
            try
            {

                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(supplierEntity);
                param.Add("@Action", "Add");
                List<SupplierEntity> result = SqlMapper.Query<SupplierEntity>(dbConnection, "SP_SupplierMaster", param, commandType: CommandType.StoredProcedure).ToList();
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


        public List<SupplierEntity> ShowSupplierDetails(SupplierEntity supplierEntity, ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", flag.ToString());
                List<SupplierEntity> result = SqlMapper.Query<SupplierEntity>(dbConnection, "SP_SupplierMaster", param, commandType: CommandType.StoredProcedure).ToList();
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


        public long DeleteSupplier(int Id, ActionFlag flag)
        {
            string flags = string.Empty;
            long result = -1;
            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", flag.ToString());
            param.Add("@SupplierId", Id);
            result = SqlMapper.Query<long>(dbConnection, "SP_SupplierMaster", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            return result;
        }


        public string UpdateSupplier(SupplierEntity supplierEntity,ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(supplierEntity);
                param.Add("@Action",flag.ToString());
                List<SupplierEntity> result = SqlMapper.Query<SupplierEntity>(dbConnection, "SP_SupplierMaster", param, commandType: CommandType.StoredProcedure).ToList();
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




    }
}

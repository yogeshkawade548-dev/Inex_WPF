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
    public class HSNRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public HSNRepository()
        {
            dbConnection = base.GetConnection();
        }
        public string AddHSNCode(HSNCodeEntity hsnEntity, ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(hsnEntity);
                param.Add("@Action", flag.ToString());
                List<HSNCodeEntity> result = SqlMapper.Query<HSNCodeEntity>(dbConnection, "SP_HSNCodeMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();
                string hsnResult = Convert.ToString(result);
                return hsnResult;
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

        public List<HSNCodeEntity> ShowHSNDetails(HSNCodeEntity hsnEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ShowDetails");
                param.Add("@HSNCode", hsnEntity.HSNCode);
                param.Add("@HSNDescription", hsnEntity.HSNDescription);
                param.Add("@GSTPercent", hsnEntity.GSTPercent);
                param.Add("@HSNStatus", hsnEntity.HSNStatus);
                List<HSNCodeEntity> result = SqlMapper.Query<HSNCodeEntity>(dbConnection, "SP_HSNCodeMaster", param, commandType: CommandType.StoredProcedure).ToList();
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

        public string UpdateHSNCode(HSNCodeEntity hsnEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(hsnEntity);
                param.Add("@Action", "HSNUpdate");
                List<HSNCodeEntity> result = SqlMapper.Query<HSNCodeEntity>(dbConnection, "SP_HSNCodeMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();
                string hsnResult = Convert.ToString(result);
                return hsnResult;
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

        public long DeleteHSN(int Id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", "Delete");
            param.Add("@HSNCodeId", Id);
            param.Add("@HSNCode", "");
            param.Add("@HSNDescription", "");
            param.Add("@GSTPercent", "");
            param.Add("@HSNStatus", "");
            long result = SqlMapper.Query<long>(dbConnection, "SP_HSNCodeMaster", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            return result;
        }


    }
}

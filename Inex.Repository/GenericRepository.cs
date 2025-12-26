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
     public class GenericRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public GenericRepository()
        {
            dbConnection = base.GetConnection();
        }
        public string AddUpdateGeneric(GenericEntity generic, ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(generic);
                param.Add("@Action", flag.ToString());
                List<GenericEntity> result = SqlMapper.Query<GenericEntity>(dbConnection, "SP_GenericMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();
                string genericResult = Convert.ToString(result);
                return genericResult;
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

        public List<GenericEntity> ShowGenericDetails(GenericEntity genericEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ShowDetails");
                param.Add("@GenericName", genericEntity.GenericName);
                param.Add("@GenericDiscription", genericEntity.GenericDiscription);
                param.Add("@GenericStatus", genericEntity.GenericStatus);
                List<GenericEntity> result = SqlMapper.Query<GenericEntity>(dbConnection, "SP_GenericMaster", param, commandType: CommandType.StoredProcedure).ToList();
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


        public long DeleteGeneric(int Id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", "Delete");
            param.Add("@GenericId", Id);
            param.Add("@GenericName", "");
            param.Add("@Genericdiscription", "");
            param.Add("@GenericStatus", "");
            long result = SqlMapper.Query<long>(dbConnection, "SP_GenericMaster", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            return result;
        }

        public string UpdateGeneric(GenericEntity genericEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(genericEntity);
                param.Add("@Action", "GenericUpdate");
                List<GenericEntity> result = SqlMapper.Query<GenericEntity>(dbConnection, "SP_GenericMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();
                string genericResult = Convert.ToString(result);
                return genericResult;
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

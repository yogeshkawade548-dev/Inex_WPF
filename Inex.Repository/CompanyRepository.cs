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
    public class CompanyRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public CompanyRepository()
        {
            dbConnection = base.GetConnection();
        }

        public string AddCompany(CompanyEntity compEntity, ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(compEntity);
                param.Add("@Action", flag.ToString());
                List<CompanyEntity> result = SqlMapper.Query<CompanyEntity>(dbConnection, "SP_CompMaster", param, commandType: CommandType.StoredProcedure).ToList();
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



        public string UpdateCompany(CompanyEntity compEntity,ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(compEntity);
                param.Add("@Action", flag.ToString());
                List<CompanyEntity> result = SqlMapper.Query<CompanyEntity>(dbConnection, "SP_CompMaster", param, commandType: CommandType.StoredProcedure).ToList();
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

        public List<CompanyEntity> ShowCompDetails(CompanyEntity compEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ShowDetails");
                param.Add("@CompanyName", compEntity.CompanyName);
                param.Add("@CompanyDiscription", compEntity.CompanyDiscription);
                param.Add("@CompanyStatus", compEntity.CompanyStatus);
                List<CompanyEntity> result = SqlMapper.Query<CompanyEntity>(dbConnection, "SP_CompMaster", param, commandType: CommandType.StoredProcedure).ToList();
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

        public long DeleteCompany(int Id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", "CompDelete");
            param.Add("@CompanyId", Id);
            param.Add("@CompanyName", "");
            param.Add("@CompanyDiscription", "");
            param.Add("@CompanyStatus", "");
            long result = SqlMapper.Query<long>(dbConnection, "SP_CompMaster", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            return result;
        }




    }
}

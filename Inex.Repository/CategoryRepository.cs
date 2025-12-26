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
    public class CategoryRepository :DBFactory
    {
        public IDbConnection dbConnection;
        public CategoryRepository()
        {
            dbConnection = base.GetConnection();
        }


        public string AddUpdateCategory(CategoryEntity category, ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(category);
                param.Add("@Action", flag.ToString());
                List<CategoryEntity> result = SqlMapper.Query<CategoryEntity>(dbConnection, "SP_CateMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();
                string cateResult = Convert.ToString(result);
                return cateResult;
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

        public string UpdateCategory(CategoryEntity cateEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(cateEntity);
                param.Add("@Action", "CateUpdate");
                List<CategoryEntity> result = SqlMapper.Query<CategoryEntity>(dbConnection, "SP_CateMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();
                string cateResult = Convert.ToString(result);
                return cateResult;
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


       public List<CategoryEntity> ShowCateDetails(CategoryEntity cateEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ShowDetails");
                param.Add("@CategoryName", cateEntity.CategoryName);
                param.Add("@CategoryStatus", cateEntity.CategoryStatus);
                List<CategoryEntity> result = SqlMapper.Query<CategoryEntity>(dbConnection, "SP_CateMaster", param, commandType: CommandType.StoredProcedure).ToList();
                dbConnection.Close();
                return result;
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

        public long DeleteCategory(int Id)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", "CateDelete");
            param.Add("@CategoryId", Id);
            param.Add("@CategoryName", "");
            param.Add("@CategoryStatus", "");
            long result = SqlMapper.Query<long>(dbConnection, "SP_CateMaster", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            return result;
        }

    }
}

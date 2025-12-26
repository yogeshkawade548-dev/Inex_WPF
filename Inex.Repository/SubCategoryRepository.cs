using Dapper;
using Inex.Common;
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
    public class SubCategoryRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public SubCategoryRepository()
        {
            dbConnection = base.GetConnection();
        }

        public string AddSubCategory(SubCateEntity subCategory, ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(subCategory);
                param.Add("@Action", flag.ToString());
                List<SubCateEntity> result = SqlMapper.Query<SubCateEntity>(dbConnection, "SP_SubCateMaster", param, commandType: CommandType.StoredProcedure).ToList();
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


        public List<SubCateEntity> ShowSubCategoryDetails(SubCateEntity subCateEntity, ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", flag.ToString());
                List<SubCateEntity> result = SqlMapper.Query<SubCateEntity>(dbConnection, "SP_SubCateMaster", param, commandType: CommandType.StoredProcedure).ToList();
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


        public string UpdateSubCategory(SubCateEntity subCateEntity, ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(subCateEntity);
                param.Add("@Action", flag.ToString());
                List<SubCateEntity> result = SqlMapper.Query<SubCateEntity>(dbConnection, "SP_SubCateMaster", param, commandType: CommandType.StoredProcedure).ToList();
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


        public long DeleteSubCategory(int Id, ActionFlag flag)
        {
            string flags = string.Empty;
            long result = -1;
            DynamicParameters param = new DynamicParameters();
            param.Add("@Action", flag.ToString());
            param.Add("@SubCategoryId", Id);
            result = SqlMapper.Query<long>(dbConnection, "SP_SubCateMaster", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
            return result;
        }


        //GET CATEGORY NAME

        public List<ItemCategoryName> GetItemCategoryName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "CategoryName");
                List<ItemCategoryName> lstSubcategory = SqlMapper.Query<ItemCategoryName>(dbConnection, "SP_SubCateMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<ItemCategoryName>();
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

    }
}

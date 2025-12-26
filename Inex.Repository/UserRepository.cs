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
     public class UserRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public UserRepository()
        {
            dbConnection = base.GetConnection();
        }

        public string AddUser(UserEntity userEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(userEntity);
                param.Add("@Action", "Add");
                List<UserEntity> result = SqlMapper.Query<UserEntity>(dbConnection, "SP_UserMaster", param, commandType: CommandType.StoredProcedure).ToList();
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


        public List<UserEntity> ShowUserDetails(UserEntity userEntity,ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", flag.ToString());
                List<UserEntity> result = SqlMapper.Query<UserEntity>(dbConnection, "SP_UserMaster", param, commandType: CommandType.StoredProcedure).ToList();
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


        public string UpdateUser(UserEntity userEntity,ActionFlag flag)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(userEntity);
                param.Add("@Action", flag.ToString());
                List<UserEntity> result = SqlMapper.Query<UserEntity>(dbConnection, "SP_UserMaster", param, commandType: CommandType.StoredProcedure).ToList();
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




        //GET Store NAME

        public List<Store_Role_Name> GetStoreName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "StoreName");
                List<Store_Role_Name> lstSubcategory = SqlMapper.Query<Store_Role_Name>(dbConnection, "SP_UserMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<Store_Role_Name>();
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



        //GET Role NAME

        public List<Store_Role_Name> GetRoleName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "RoleName");
                List<Store_Role_Name> lstSubcategory = SqlMapper.Query<Store_Role_Name>(dbConnection, "SP_UserMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<Store_Role_Name>();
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

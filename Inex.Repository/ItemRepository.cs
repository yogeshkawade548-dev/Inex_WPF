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
    public class ItemRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public ItemRepository()
        {
            dbConnection = base.GetConnection();
        }


        public string AddItem(ItemEntity itemEntity)
        {
            try
            {
                dbConnection.Open();
                DynamicParameters param = new DynamicParameters(itemEntity);
                param.Add("@Action", "Add");
                List<ItemEntity> result = SqlMapper.Query<ItemEntity>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();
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

        public List<ItemName> GetItemTypeName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ItemTypeName");
                List<ItemName> lstSubcategory = SqlMapper.Query<ItemName>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<ItemName>();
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

        public List<ItemName> GetClassName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ClassName");
                List<ItemName> lstSubcategory = SqlMapper.Query<ItemName>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<ItemName>();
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


        public List<ItemName> GetCategoryName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "CategoryName");
                List<ItemName> lstSubcategory = SqlMapper.Query<ItemName>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<ItemName>();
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

        public List<ItemName> GetCompanyName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "CompanyName");
                List<ItemName> lstSubcategory = SqlMapper.Query<ItemName>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<ItemName>();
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


        public List<ItemName> GetSupplierName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "SupplierName");
                List<ItemName> lstSubcategory = SqlMapper.Query<ItemName>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<ItemName>();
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

        public List<ItemName> GetUOMName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "UOMName");
                List<ItemName> lstSubcategory = SqlMapper.Query<ItemName>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<ItemName>();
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

        public List<ItemName> GetGenericName()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "GenericName");
                List<ItemName> lstSubcategory = SqlMapper.Query<ItemName>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<ItemName>();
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


        public List<ItemName> GetHSNCode()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "HSNCode");
                List<ItemName> lstSubcategory = SqlMapper.Query<ItemName>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstSubcategory.Count > 0)
                {
                    return lstSubcategory;
                }
                else
                {
                    return new List<ItemName>();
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




        public List<ItemEntity> GetItemList()
        {
            try
            {

                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", ActionFlag.Display.ToString());
                List<ItemEntity> lstItem = SqlMapper.Query<ItemEntity>(dbConnection, "SP_ItemMaster", param, commandType: CommandType.StoredProcedure).ToList();

                if (lstItem.Count > 0)
                {
                    return lstItem;
                }
                else
                {
                    return new List<ItemEntity>();
                }

            }
            catch (Exception ex)
            {
                return new List<ItemEntity>();
            }
            finally
            {
                base.CloseConnection();
            }
        }

    }
}

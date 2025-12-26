using Dapper;
using Inex.Common;
using Inex.Entity.Indent;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inex.Repository.Indent
{
    public class IndentRepository : DBFactory
    {
        public IDbConnection dbConnection;
        public IndentRepository()
        {
            dbConnection = base.GetConnection();
        }

        public List<IndentItemEntity> GetFromStoreName()
        {
            try
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "FromStore");
                List<IndentItemEntity> lstIndentItem = SqlMapper.Query<IndentItemEntity>(dbConnection, "SP_InvIndentHeaderManager", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstIndentItem.Count > 0)
                {
                    return lstIndentItem;
                }
                else
                {
                    return new List<IndentItemEntity>();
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

        public List<IndentItemEntity> GetItemName()
        {
            try
            {
                DynamicParameters param = new DynamicParameters();
                param.Add("@Action", "ItemName");
                List<IndentItemEntity> lstItemName = SqlMapper.Query<IndentItemEntity>(dbConnection, "SP_InvIndentHeaderManager", param, commandType: CommandType.StoredProcedure).ToList();
                if (lstItemName.Count > 0)
                {
                    return lstItemName;
                }
                else
                {
                    return new List<IndentItemEntity>();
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

        public string InsertIndentItemRepository(IndentItemEntity objItemEntity, List<IndentItemDetailEntity> listIndentItemDetailEntity, ActionFlag flag)
        {
            try
            {
                DynamicParameters param = new DynamicParameters(objItemEntity);
                param.Add("@Action", flag.ToString());
                DataTable DTItemDetails = new ListConverter().ToDataTable<IndentItemDetailEntity>(listIndentItemDetailEntity);
                DTItemDetails.SetTypeName("IndentItemDetailUsingType");//InvPOMaterial
                param.Add("@IndentItemType", DTItemDetails.AsTableValuedParameter("IndentItemDetailUsingType"));
                string returnResult = SqlMapper.Query<string>(dbConnection, "SP_InvIndentHeaderManager", param, commandType: CommandType.StoredProcedure).First();
                return returnResult;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                base.CloseConnection();
            }
        }


        public List<IndentItemEntity> GetItemHeader(IndentItemEntity objIndentHeader)
        {
            try
            {
                DynamicParameters param = new DynamicParameters(objIndentHeader);
                param.Add("@Action", ActionFlag.Find.ToString());
                List<IndentItemEntity> returnResult = SqlMapper.Query<IndentItemEntity>(dbConnection, "SP_IndentItemLookupManager", param, commandType: CommandType.StoredProcedure).ToList();
				return returnResult;
            }
            catch(Exception e)
            {
                return null;
            }
            finally
            {
                base.CloseConnection();
            }
        }


		public string ApproveRejectIndent(IndentItemEntity indentItemEntity)
		{
			try
			{
				DynamicParameters param = new DynamicParameters(indentItemEntity);
				param.Add("@Action", "ApproveRejectIndent");
				string returnResult = SqlMapper.Query<string>(dbConnection, "SP_IndentItemLookupManager", param, commandType: CommandType.StoredProcedure).FirstOrDefault();
				return returnResult;

			}
			catch (Exception ex)
			{
				return null;
			}
			finally
			{
				base.CloseConnection();
			}
		}






		public string UpdateIndentItemRepository(IndentItemEntity objItemEntity, List<IndentItemDetailEntity> listIndentItemDetailEntity, ActionFlag flag)
        {
            try
            {
                DynamicParameters param = new DynamicParameters(objItemEntity);
                param.Add("@Action", flag.ToString());
                DataTable DTItemDetails = new ListConverter().ToDataTable<IndentItemDetailEntity>(listIndentItemDetailEntity);
                DTItemDetails.SetTypeName("IndentItemDetailUsingType");//InvPOMaterial
                param.Add("@IndentItemType", DTItemDetails.AsTableValuedParameter("IndentItemDetailUsingType"));
                string returnResult = SqlMapper.Query<string>(dbConnection, "SP_InvIndentHeaderManager", param, commandType: CommandType.StoredProcedure).First();
                return returnResult;
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                base.CloseConnection();
            }
        }


		public List<IndentItemDetailEntity> GetIndentItemDetailRepository(IndentItemEntity objItemHeaderEntity)
		{
			try
			{
				DynamicParameters param = new DynamicParameters(objItemHeaderEntity);
				param.Add("@Action", "FindByIndentNo".ToString());
				List<IndentItemDetailEntity> returnResult = SqlMapper.Query<IndentItemDetailEntity>(dbConnection, "SP_IndentItemLookupManager", param, commandType: CommandType.StoredProcedure).ToList();
				return returnResult;
			}
			catch (Exception ex)
			{
				return null;
			}
			finally
			{
				base.CloseConnection();
			}
		}

		public List<IndentView> GetIndentForIssueToDeptRep(IndentItemEntity objItemHeaderEntity)
		{
			try
			{
				DynamicParameters param = new DynamicParameters(objItemHeaderEntity);
				param.Add("@Action", "IssueToIndentNo");
				List<IndentView> returnResult = SqlMapper.Query<IndentView>(dbConnection, "SP_InvIndentHeaderManager", param, commandType: CommandType.StoredProcedure).ToList();
				return returnResult;
			}
			catch (Exception ex)
			{
				return null;
			}
			finally
			{
				base.CloseConnection();
			}
		}


		public string AutoGenerateIndentNoRepository(IndentItemEntity objItemEntity)
		{
			try
			{
				DynamicParameters param = new DynamicParameters(objItemEntity);
				param.Add("@Action", "AutoIndentNo".ToString());
				string returnResult = SqlMapper.Query<string>(dbConnection, "SP_InvIndentHeaderManager", param, commandType: CommandType.StoredProcedure).First();
				return returnResult;
			}

			catch (Exception ex)
			{
				return null;
			}
			finally
			{
				base.CloseConnection();
			}
		}




		
	}
}

using Inex.Business;
using Inex.Business.Indent;
using Inex.Common;
using Inex.Entity.Indent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Inex.Inventory.Indent
{
	/// <summary>
	/// Interaction logic for IndentItemLookUp.xaml
	/// </summary>
	public partial class IndentItemLookUp : Window
	{
		BLStore objBlStore = new BLStore();
		BLIndent blIndent = new BLIndent();
		BLItemMaster blItemMasterl = new BLItemMaster();
		IndentItemEntity objindentItemEntity = new IndentItemEntity();
		IndentItemDetailEntity objIndentItemDetailEntity = new IndentItemDetailEntity();
		public string LocalIndentId { get; set; }


		public IndentItemLookUp()
		{
			InitializeComponent();

			if (ApplicationSetting.isAdmin == true)
			{
				this.ddlFromStore.DisplayMemberPath = "StoreName";
				this.ddlFromStore.SelectedValuePath = "StoreId";
				this.ddlFromStore.ItemsSource = objBlStore.GetStoreList();
				btnAuthorize.IsEnabled = true;


			}
			else
			{
				this.ddlFromStore.DisplayMemberPath = "StoreName";
				this.ddlFromStore.SelectedValuePath = "StoreId";
				this.ddlFromStore.ItemsSource = objBlStore.GetStoreForCombo(ApplicationSetting.StoreId);
				if (this.ddlFromStore.ItemsSource != null)
				{
					this.ddlFromStore.SelectedIndex = 0;
				}
			}

			this.ddlToStore.DisplayMemberPath = "StoreName";
			this.ddlToStore.SelectedValuePath = "StoreId";
			this.ddlToStore.ItemsSource = objBlStore.GetStoreList();
		}



		private void ChkUsingStore_Checked(object sender, RoutedEventArgs e)
		{
			if (ChkUsingStore.IsChecked == true)
			{
				ddlFromStore.IsEnabled = true;
				ddlToStore.IsEnabled = true;
			}
			else
			{
				ddlFromStore.IsEnabled = false;
				ddlToStore.IsEnabled = false;
			}
		}

		private void ChkUsingDate_Checked(object sender, RoutedEventArgs e)
		{
			if (ChkUsingDate.IsChecked == true)
			{
				dpFrom.IsEnabled = true;
				dpTo.IsEnabled = true;
			}
			else
			{
				dpFrom.IsEnabled = false;
				dpTo.IsEnabled = false;
			}
		}

		private void btnSearch_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				objindentItemEntity.IndentNo = null;
				objindentItemEntity.FromDate = null;
				objindentItemEntity.Todate = null;
				objindentItemEntity.StoreId = 0;
				objindentItemEntity.ToStoreId = 0;
				objindentItemEntity.IsApproved = false;
				objindentItemEntity.IndentNo = txtIndentNo.Text.Trim().ToString();


				if (ChkUsingDate.IsChecked == true)
				{
					objindentItemEntity.FromDate = Convert.ToDateTime(dpFrom.Text);
					objindentItemEntity.Todate = Convert.ToDateTime(dpTo.Text);
				}
				if (ChkUsingStore.IsChecked == true)
				{
					if (ddlFromStore.SelectedItem != null)
					{
						objindentItemEntity.StoreId = (int)ddlFromStore.SelectedValue;
					}
					if (ddlToStore.SelectedItem != null)
					{
						objindentItemEntity.ToStoreId = (int)ddlToStore.SelectedValue;
					}
				}

				if (ChkIsApproved.IsChecked == true)
				{
					objindentItemEntity.IsApproved = true;
				}
				List<IndentItemEntity> lstItemHeader = blIndent.GetItemHeader(objindentItemEntity);
				dgIndentHeader.ItemsSource = null;
				dgIndentHeader.ItemsSource = lstItemHeader;
				dgIndentItems.ItemsSource = null;
			}
			catch (Exception ex)
			{
				ResultResponceDialog.ShowErrorMessage(ex);
			}
		}

		private void EyeHeaderView_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				objindentItemEntity.IndentId = (Int64)((IndentItemEntity)dgIndentHeader.SelectedItem).IndentId;
				objindentItemEntity.IndentNo = (string)((IndentItemEntity)dgIndentHeader.SelectedItem).IndentNo;

				List<IndentItemDetailEntity> lstItemdetail = blIndent.GetIndentItemDetails(objindentItemEntity);

				if (lstItemdetail.Count > 0)
				{
					dgIndentItems.ItemsSource = null;
					dgIndentItems.ItemsSource = lstItemdetail;
				}
				else
				{
					dgIndentItems.ItemsSource = new List<IndentItemDetailEntity>();
					ResultResponceDialog.ShowWarningMessage("Result Not Found");
				}
			}
			catch (Exception ex)
			{
				ResultResponceDialog.ShowErrorMessage(ex);
			}
		}

		private void btnClose_Click(object sender, RoutedEventArgs e)
		{
			this.Close();
		}

		private void btnAuthorize_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				ApproveRejectIndent(sender, e, true);
			}
			catch(Exception ex)
			{
				ResultResponceDialog.ShowErrorMessage(ex);
			}
		}

		private void ApproveRejectIndent(object sender, RoutedEventArgs e, bool isApproved)
		{
			MessageBoxResult messageBoxResult = ResultResponceDialog.ShowConfirmMessage("Are you sure to Put Up this Indent Quantity?", "");
			string result;
			if (objindentItemEntity.IndentId != null)
			{
				if (messageBoxResult == MessageBoxResult.Yes)
				{
					if (isApproved)
					{
						objindentItemEntity.IsApproved = isApproved;
					}
					else
					{
						objindentItemEntity.IsCancelled = true;
					}
					objindentItemEntity.Remark = txtRemark.Text.Trim().ToString();
					result = blIndent.ApproveRejectIndent(objindentItemEntity);
					btnSearch_Click(sender, e);
					dgIndentItems.ItemsSource = null;
				}
			}
		}

		private void btnReject_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				ApproveRejectIndent(sender, e, false);
			}
			catch(Exception ex)
			{
				ResultResponceDialog.ShowErrorMessage(ex);
			}
		}
	}
}


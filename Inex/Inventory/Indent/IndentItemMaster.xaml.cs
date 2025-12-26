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
    public partial class IndentItemMaster : Window
    {
        BLStore objBlStore = new BLStore();
        BLIndent objindentItemBL = new BLIndent();
        BLItemMaster objitembl = new BLItemMaster();
        IndentItemEntity objindentItemEntity = new IndentItemEntity();
       
        public string LocalIndentId { get; set; }

        public IndentItemMaster()
        {
            InitializeComponent();
            ControlsTabIndex();
            objindentItemEntity.IndentId = 0;
            if (ApplicationSetting.isAdmin == true)
            {
                this.ddlFromStore.DisplayMemberPath = "StoreName";
                this.ddlFromStore.SelectedValuePath = "StoreId";
                this.ddlFromStore.ItemsSource = objBlStore.GetStoreList();
                btnAutorizedIndent.IsEnabled = false;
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

            this.dgIndent.ItemsSource = new List<IndentItemDetailEntity>();
            this.ddlItemName.DisplayMemberPath = "ItemName";
            this.ddlItemName.SelectedValuePath = "ItemId";
            this.ddlItemName.ItemsSource = objitembl.GetItemList();

        }


        public bool Validate()
        {
            try
            {
                if ((ddlFromStore.SelectedValue == null && ddlToStore.SelectedValue == null))
                {
                    ResultResponceDialog.ShowWarningMessage("Invalid Store Name...");
                    ddlToStore.Focus();
                    return false;
                }
                if ((ddlFromStore.SelectedValue.ToString() == ddlToStore.SelectedValue.ToString()))
                {
                    ResultResponceDialog.ShowWarningMessage("Invalid Store Name...");
                    ddlFromStore.Focus();
                    return false;
                }
                else if (rdbNormal.IsChecked == false && rdbIsUrgent.IsChecked == false)
                {
                    ResultResponceDialog.ShowWarningMessage("Status Value not selected");
                    rdbNormal.Focus();
                    return false;
                }
                else
                {

                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        private void btnSaveIndentItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validate())
                {
                    string result = "";
                    bool isCheck = true;

                    List<IndentItemDetailEntity> listIndentItemDetailEntity = new List<IndentItemDetailEntity>();

                    foreach (var item in this.dgIndent.View.Records)
                    {
                        IndentItemDetailEntity objindentDetailItemEntity = new IndentItemDetailEntity();
                        //Get the row data of the rows 
                        objindentDetailItemEntity = item.Data as IndentItemDetailEntity;
                        listIndentItemDetailEntity.Add(objindentDetailItemEntity);
                    }

                    if (listIndentItemDetailEntity.Count > 0)
                    {

                        objindentItemEntity.IndentNo = txtIndentNo.Text;
                        objindentItemEntity.Date = Convert.ToDateTime(dtpIndentDate.Text);
                        objindentItemEntity.Time = DateTime.Now.ToLocalTime();
                        objindentItemEntity.StoreId = (int)ddlFromStore.SelectedValue;
                        objindentItemEntity.ToStoreId = (int)ddlToStore.SelectedValue;
                        objindentItemEntity.IpdNo = null;
                        objindentItemEntity.DrId = null;

                        if (rdbNormal.IsChecked == true)
                        {
                            objindentItemEntity.IsUrgent = false;
                        }
                        else
                        {
                            objindentItemEntity.IsUrgent = true;
                        }

                        objindentItemEntity.Remark = txtHeaderRemark.Text;
                        objindentItemEntity.TotalValue = null;
                        objindentItemEntity.Closed = false;
                        objindentItemEntity.ClosedOnIssue = false;
                        objindentItemEntity.AddedBy = ApplicationSetting.UserId;
                        objindentItemEntity.UpdatedBy = ApplicationSetting.UserId;
                        objindentItemEntity.IsCancelled = false;

                        if (ChkApproved.IsChecked == true)
                        {
                            objindentItemEntity.IsApproved = true;
                        }
                        else
                        {
                            objindentItemEntity.IsApproved = false;
                        }

                        objindentItemEntity.ApprovedDate = null;
                        objindentItemEntity.ComputerName = ApplicationSetting.SystemName;
                        objindentItemEntity.isPrinted = false;
                        objindentItemEntity.ClosedOnIssueForPO = false;
                        objindentItemEntity.ClosedOnIssueForRequsion = false;
                        objindentItemEntity.AmmendmentNo = null;
                        objindentItemEntity.AmmendmentDate = null;
                        objindentItemEntity.IsOld = false;
                        objindentItemEntity.AuthorisedBy = 0;

                        if (objindentItemEntity.IndentId <= 0)
                        {
                            LocalIndentId = objindentItemBL.InsertIndentItemBL(objindentItemEntity, listIndentItemDetailEntity, ActionFlag.Add);
                            ResultResponceDialog.ShowSucessMessage("Record Inserted Successfully.");
                            ResetAllControl();
                        }
                        else if (objindentItemEntity.IndentId > 0)
                        {
                            LocalIndentId = objindentItemBL.UpdateIndentItemBL(objindentItemEntity, listIndentItemDetailEntity, ActionFlag.Update);
                            ResultResponceDialog.ShowSucessMessage("Record Updated Successfully.");
                            ResetAllControl();
                        }
                    }
                    else
                    {
                        ResultResponceDialog.ShowWarningMessage("Please Fill required Data..");
                    }
                }
               // MainWindow.HideBusyIndicator();
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        public void ResetAllControl()
        {
            txtIndentNo.Text = string.Empty;
            dtpIndentDate.Text = DateTime.Today.ToShortDateString();
            ddlFromStore.SelectedIndex = 0;
            ddlToStore.SelectedIndex = -1;
            rdbNormal.IsChecked = false;
            rdbIsUrgent.IsChecked = false;
            txtHeaderRemark.Text = string.Empty;

            dgIndent.ItemsSource = new List<IndentItemDetailEntity>();
            objindentItemEntity.IndentId = 0;
        }

        private void btnAutorizedIndent_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }




        private void ControlsTabIndex()
        {
            ddlFromStore.TabIndex = 0;
            ddlToStore.TabIndex = 1;
            dtpIndentDate.TabIndex = 2;
            rdbNormal.TabIndex = 3;
            rdbIsUrgent.TabIndex = 4;
            txtHeaderRemark.TabIndex = 5;
            ChkApproved.TabIndex = 6;
            dgIndent.TabIndex = 7;
            btnSaveIndentItem.TabIndex = 8;
            btnClose.TabIndex = 9;
        }

		public void AutoGenerateIndentNo()
		{
			try
			{
				string strIndentNo = objindentItemBL.AutoGenerateIndentNoBL(objindentItemEntity);
				txtIndentNo.Text = strIndentNo;
			}
			catch (Exception ex)
			{
				ResultResponceDialog.ShowErrorMessage(ex);
			}
		}


	}
}

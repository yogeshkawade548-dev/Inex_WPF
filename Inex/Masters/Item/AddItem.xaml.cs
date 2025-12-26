using Inex.Business;
using Inex.Common;
using Inex.Entity;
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

namespace Inex.Masters.Inventory.Item
{

    public partial class AddItem : Window
    {
        string res;
        ItemEntity itemEntity;
        BLItemMaster blItemMaster = null;
        public AddItem()
        {
            InitializeComponent();
            blItemMaster = new BLItemMaster();
            loadData();
        }

        private void loadData()
        {
            this.comboType.DisplayMemberPath = "ItemTypeName";
            this.comboType.SelectedValuePath = "ItemTypeId";
            this.comboType.ItemsSource = blItemMaster.GetItemTypeName();

            this.ComboClass.DisplayMemberPath = "ClassName";
            this.ComboClass.SelectedValuePath = "ClassTypeId";
            this.ComboClass.ItemsSource = blItemMaster.GetClassName();

            this.ComboCategory.DisplayMemberPath = "CategoryName";
            this.ComboCategory.SelectedValuePath = "CategoryId";
            this.ComboCategory.ItemsSource = blItemMaster.GetCategoryName();

            this.ComboCompany.DisplayMemberPath = "CompanyName";
            this.ComboCompany.SelectedValuePath = "CompanyId";
            this.ComboCompany.ItemsSource = blItemMaster.GetCompanyName();

            this.ComboSupplier.DisplayMemberPath = "SupplierName";
            this.ComboSupplier.SelectedValuePath = "SupplierId";
            this.ComboSupplier.ItemsSource = blItemMaster.GetSupplierName();

            this.ComboStokingUOM.DisplayMemberPath = "UOMName";
            this.ComboStokingUOM.SelectedValuePath = "UOMId";
            this.ComboStokingUOM.ItemsSource = blItemMaster.GetUOMName();

            this.ComboPurchaseUOM.DisplayMemberPath = "UOMName";
            this.ComboPurchaseUOM.SelectedValuePath = "UOMId";
            this.ComboPurchaseUOM.ItemsSource = blItemMaster.GetUOMName();

            this.ComboGenericName.DisplayMemberPath = "GenericName";
            this.ComboGenericName.SelectedValuePath = "GenericId";
            this.ComboGenericName.ItemsSource = blItemMaster.GetGenericName();

            this.ComboHSNCode.DisplayMemberPath = "HSNCode";
            this.ComboHSNCode.SelectedValuePath = "HSNCodeId";
            this.ComboHSNCode.ItemsSource = blItemMaster.GetHSNCode();
        }



        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                blItemMaster = new BLItemMaster();
                itemEntity = new ItemEntity();
                itemEntity.ItemName = txtItemName.Text;
                itemEntity.PurchaseRate = txtPurchaserate.Text;
                itemEntity.ShortName = txtShortName.Text;
                itemEntity.ItemTypeId = (int)comboType.SelectedValue;
                itemEntity.ClassTypeId = (int)ComboClass.SelectedValue;
                itemEntity.CategoryId = (int)ComboCategory.SelectedValue;
                itemEntity.CompanyId = (int)ComboCompany.SelectedValue;
                itemEntity.SupplierId = (int)ComboSupplier.SelectedValue;
                itemEntity.UOMId = (int)ComboStokingUOM.SelectedValue;
                itemEntity.UOMId = (int)ComboPurchaseUOM.SelectedValue;
                itemEntity.GenericId = (int)ComboGenericName.SelectedValue;
                itemEntity.HSNCodeId = (int)ComboHSNCode.SelectedValue;
                itemEntity.GST = txtGST.Text;
                itemEntity.ConvFactor = txtConvFactor.Text;
                //itemEntity.Inclusive = ckInclusive.Click;
                //itemEntity.IsScheduleH1 = ckScheduleH1.Text;
                //itemEntity.BatchesRequired = ckBatchRequired.Text;
                //itemEntity.Narcotic = ckNarcotic.Text;
                if (itemEntity.IsScheduleH1 == true)
                {
                    ckScheduleH1.IsChecked = true;
                }
                else
                {
                    ckScheduleH1.IsChecked = false;
                }

                if (itemEntity.Inclusive == true)
                {
                    ckInclusive.IsChecked = true;
                }
                else
                {
                    ckInclusive.IsChecked = false;
                }
                if (itemEntity.BatchesRequired == true)
                {
                    ckBatchRequired.IsChecked = true;
                }
                else
                {
                    ckBatchRequired.IsChecked = false;
                }
                if (itemEntity.Narcotic == true)
                {
                    ckNarcotic.IsChecked = true;
                }
                else
                {
                    ckNarcotic.IsChecked = false;
                }
              
                blItemMaster.AddItem(itemEntity);
                ResultResponceDialog.ShowSucessMessage("Record Added Successfully");
              
                this.Close();

            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }
    }
}

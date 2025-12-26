using Inex.Business;
using Inex.Common;
using Inex.Entity;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Inex.Masters.Inventory.SubCatego
{

    public partial class SubCategory : Window
    {
        string res;
        SubCateEntity subcateEntity;
        BLSubCategory blsubCate = null;

        public SubCategory()
        {

            InitializeComponent();
            blsubCate = new BLSubCategory();
        }
        //Data show in combo box
        private void itemSubCategory_Loaded(object sender, RoutedEventArgs e)
            {
                this.ItemCategory.ItemsSource = blsubCate.GetItemCategoryName();
                this.txtItemcate.DisplayMemberPath = "CategoryName";
                this.txtItemcate.SelectedValuePath = "CategoryId";
                this.txtItemcate.ItemsSource = blsubCate.GetItemCategoryName();

                this.txtItemCategory.DisplayMemberPath = "CategoryName";
                this.txtItemCategory.SelectedValuePath = "CategoryId";
                this.txtItemCategory.ItemsSource = blsubCate.GetItemCategoryName();

            }
        private void btnAddSubCategory_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {
                    blsubCate = new BLSubCategory();
                    subcateEntity = new SubCateEntity();
                    subcateEntity.SubCategoryName = txtSubCategory.Text;
                    subcateEntity.SubCategoryStatus = comboSubCateStatus.Text;
                    //subcateEntity.CategoryId =  (int)txtItemCategory.SelectedValue;
                    blsubCate.AddSubCategory(subcateEntity);
                    ResultResponceDialog.ShowSucessMessage("Record Added Successfully");
                    clear();
                }
                else
                {
                    ResultResponceDialog.ShowWarningMessage("Unable to Perform Opration!");
                }
                btnSearch_Click( sender,  e);
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        private void btnUpdateCategory_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {

                    blsubCate = new BLSubCategory();
                    subcateEntity = new SubCateEntity();
                    SubCateEntity row = dgSubCategory.SelectedItem as SubCateEntity;

                    subcateEntity.SubCategoryName = txtSubCategory.Text;
                    subcateEntity.SubCategoryStatus = comboSubCateStatus.Text;
                    subcateEntity.CategoryId = (int)txtItemCategory.SelectedValue;

                    if (res != null || row.SubCategoryId > 0)
                    {
                        subcateEntity.SubCategoryId = row.SubCategoryId;
                        blsubCate.UpdateSubCategory(subcateEntity);
                        ResultResponceDialog.ShowSucessMessage("Record Updated Successfully");
                        clear();
                    }
                    btnSearch_Click(sender, e);
                    btnUpdateCategory.Visibility = Visibility.Hidden;
                    btnAddSubCategory.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                blsubCate = new BLSubCategory();
                subcateEntity = new SubCateEntity();
                subcateEntity.SubCategoryName = txtSubCate.Text;
               // subcateEntity.CategoryId = (int)txtItemcate.SelectedValue;
                String itemCategoryId = (this.txtItemcate.SelectedValue == null) ? (string)this.txtItemcate.SelectedValue : this.txtItemcate.SelectedValue.ToString();
                subcateEntity.SubCategoryStatus = comboSubStatus.Text;
                dgSubCategory.ItemsSource = blsubCate.ShowSubCategoryDetails(subcateEntity);
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }

        }


        private void clear()
        {
            txtSubCategory.Text = "";
            comboSubCateStatus.Text = "";
            txtItemCategory.Text = "";
        }

        public bool Validation()
        {
            bool isValidate = false;

            if (string.IsNullOrEmpty(txtSubCategory.Text))
            {

                ResultResponceDialog.ShowWarningMessage("Please Enter SubCategory");
                txtSubCategory.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(comboSubCateStatus.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please select Status");
                comboSubCateStatus.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtItemCategory.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Select Category Item");
                txtItemCategory.Focus();
                return isValidate;
            }

            isValidate = true;
            return isValidate;

        }
     
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SubCateEntity row = dgSubCategory.SelectedItem as SubCateEntity;
                if (row != null)
                {
                    txtSubCategory.Text = row.SubCategoryName;
                    comboSubCateStatus.Text = row.SubCategoryStatus;
                    txtItemCategory.SelectedIndex = row.CategoryId;
                }
                btnAddSubCategory.Visibility = Visibility.Hidden;
                btnUpdateCategory.Visibility = Visibility.Visible;
                btnSearch_Click(sender, e);
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
          
        }

       

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult messageBoxResult = ResultResponceDialog.ShowConfirmMessage("Do You Really Want to Delete?", "Are You Sure?");
            if (messageBoxResult == MessageBoxResult.Yes)
            {
                subcateEntity = new SubCateEntity();
                SubCateEntity row = dgSubCategory.SelectedItem as SubCateEntity;

                if (res != null || row.SubCategoryId > 0)
                {
                    long res = blsubCate.DeleteSubCategory(row.SubCategoryId);
                    ResultResponceDialog.ShowSucessMessage("Record Deleted Successfully");
                    clear();
                }
                else
                {
                    ResultResponceDialog.ShowWarningMessage("Record is already in Use");
                }
                btnSearch_Click(sender, e);
            }
        }
    }
}

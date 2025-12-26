using Inex.Business;
using Inex.Common;
using Inex.Entity;
using System;
using System.Windows;

namespace Inex.Masters.Inventory.Category
{

    public partial class ItemCategory : Window
    {
        string res;
        CategoryEntity cateEntity;
        BLCategory blCate = null;
        public ItemCategory()
        {
            InitializeComponent();
        }

        private void btnAddCompanyDockPanel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {

                    blCate = new BLCategory();
                    cateEntity = new CategoryEntity();
                    cateEntity.CategoryName = txtCategoryName.Text;
                    cateEntity.CategoryStatus = comboCategoryStatus.Text;
                    blCate.AddUpdateCategory(cateEntity);
                    ResultResponceDialog.ShowSucessMessage("Record Added Successfully");
                    clear();
                }
                else
                {
                    ResultResponceDialog.ShowWarningMessage("Unable to Perform Opration!");
                }
                btnSearch_Click(sender, e);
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
                blCate = new BLCategory();
                cateEntity = new CategoryEntity();
                cateEntity.CategoryName = txtCateName.Text;
                cateEntity.CategoryStatus = txtCateStatus.Text;
                dgCategory.ItemsSource = blCate.GetCategoryDetails(cateEntity);
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CategoryEntity row = dgCategory.SelectedItem as CategoryEntity;
                if (row != null)
                {
                    txtCateName.Text = row.CategoryName;
                    txtCateStatus.Text = row.CategoryStatus;
                }
                btnUpdate.Visibility = Visibility.Visible;
                btnSearch.Visibility = Visibility.Hidden;
                btnSearch_Click(sender, e);
            }
            catch (Exception ex) 
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            blCate = new BLCategory();
            cateEntity = new CategoryEntity();
            CategoryEntity row = dgCategory.SelectedItem as CategoryEntity;

            cateEntity.CategoryName = txtCateName.Text;
            cateEntity.CategoryStatus = txtCateStatus.Text;
            if (res != null || row.CategoryId > 0)
            {
                cateEntity.CategoryId = row.CategoryId;
                blCate.UpdateCategory(cateEntity);
                ResultResponceDialog.ShowSucessMessage("Record Updated Successfully");
                clear();
            }
            btnSearch_Click(sender, e);
            btnUpdate.Visibility = Visibility.Hidden;
            btnSearch.Visibility = Visibility.Visible;
            btnSearch_Click(sender, e);
        }


        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {

            MessageBoxResult messageBoxResult = ResultResponceDialog.ShowConfirmMessage("Do You Really Want to Delete?", "Are You Sure?");
            if (messageBoxResult == MessageBoxResult.Yes)
            {
                cateEntity = new CategoryEntity();
                CategoryEntity row = dgCategory.SelectedItem as CategoryEntity;
                if (res != null || row.CategoryId > 0)
                {
                    long res = blCate.DeleteCategory(row.CategoryId);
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


        public bool Validation()
        {
            bool isValidate = false;

            if (string.IsNullOrEmpty(txtCategoryName.Text))
            {

                ResultResponceDialog.ShowWarningMessage("Please Enter Category Name");
                txtCategoryName.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(comboCategoryStatus.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Select Status");
                comboCategoryStatus.Focus();
                return isValidate;
            }
            isValidate = true;
            return isValidate;
        }

        private void clear()
        {
            txtCategoryName.Text = "";
            comboCategoryStatus.Text = "";
            txtCateName.Text = "";
            txtCateStatus.Text = "";
        }

       
    }
}

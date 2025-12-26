using Inex.Business;
using Inex.Common;
using Inex.Entity;
using System.Windows;


namespace Inex.Masters.Inventory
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
            if (Validation())
            {

                blCate = new BLCategory();
                cateEntity = new CategoryEntity();
                cateEntity.CategoryName = txtCategoryName.Text;
                cateEntity.CategoryStatus = comboCategoryStatus.Text;

                blCate.AddUpdateCategory(cateEntity);
                MessageBox.Show("Records saved");
                clear();
            }

        }



        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            CategoryEntity row = dgCategory.SelectedItem as CategoryEntity;
            if (row != null)
            {
                txtCateName.Text = row.CategoryName;
                txtCateStatus.Text = row.CategoryStatus;
            }
            btnUpdate.Visibility = Visibility.Visible;
            btnSearch.Visibility = Visibility.Hidden;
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
                MessageBox.Show("Records Updated");
                clear();
            }
            btnSearch_Click(sender, e);
            btnUpdate.Visibility = Visibility.Hidden;
            btnSearch.Visibility = Visibility.Visible;
        }





        public bool Validation()
        {
            bool isValidate = false;

            if (string.IsNullOrEmpty(txtCategoryName.Text))
            {

                MessageBox.Show("Please Enter Category Name");
                txtCategoryName.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(comboCategoryStatus.Text))
            {
                MessageBox.Show("Please Select Status");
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

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            blCate = new BLCategory();
            cateEntity = new CategoryEntity();
            cateEntity.CategoryName = txtCateName.Text;
            cateEntity.CategoryStatus = txtCateStatus.Text;
            dgCategory.ItemsSource = blCate.GetCategoryDetails(cateEntity);
        }



        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {

            MessageBoxResult messageBoxResult = ResultResponceDialog.ShowConfirmMessage("Do You Really Want to Delete?", "Are You Sure?");
            if (messageBoxResult == MessageBoxResult.Yes)
            {

                // MessageBox.Show("Do You Really Want to Delete?", "Are You Sure?");
                cateEntity = new CategoryEntity();
                CategoryEntity row = dgCategory.SelectedItem as CategoryEntity;
                if (res != null || row.CategoryId > 0)
                {
                    long res = blCate.DeleteCategory(row.CategoryId);
                    MessageBox.Show("Record Deleted Successfully");
                    clear();
                }
                btnSearch_Click(sender, e);
            }
        }

    }
}

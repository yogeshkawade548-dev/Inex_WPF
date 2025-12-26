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

namespace Inex.Masters.Inventory.Store
{
    
    public partial class StoreMaster : Window
    {
        string res;
        StoreEntity storeEntity;
        BLStore blStore = null;

        public StoreMaster()
        {
            InitializeComponent();
        }

        private void btnAddStoreName_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {
                    blStore = new BLStore();
                    storeEntity = new StoreEntity();
                    storeEntity.StoreName = txtStoreName.Text;
                    storeEntity.StoreDescription = txtstoreDescription.Text;
                    storeEntity.StoreStatus = comboStoreStatus.Text;
                    blStore.AddStore(storeEntity);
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
                blStore = new BLStore();
                storeEntity = new StoreEntity();
                storeEntity.StoreName = txtName.Text;
                storeEntity.StoreDescription = txtStoreDescri.Text;
                storeEntity.StoreStatus = txtStatus.Text;
                dgStore.ItemsSource = blStore.ShowStoreDetails(storeEntity);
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
                StoreEntity row = dgStore.SelectedItem as StoreEntity;
                if (row != null)
                {
                    txtStoreName.Text = row.StoreName;
                    txtstoreDescription.Text = row.StoreDescription;
                    comboStoreStatus.Text = row.StoreStatus;
                }
                btnAddStoreName.Visibility = Visibility.Hidden;
                btnUpdateStore.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        private void btnUpdateStore_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {

                    blStore = new BLStore();
                    storeEntity = new StoreEntity();
                    StoreEntity row = dgStore.SelectedItem as StoreEntity;

                    storeEntity.StoreName = txtStoreName.Text;
                    storeEntity.StoreDescription = txtstoreDescription.Text;
                    storeEntity.StoreStatus = comboStoreStatus.Text;

                    if (res != null || row.StoreId > 0)
                    {
                        storeEntity.StoreId = row.StoreId;
                        blStore.UpdateStore(storeEntity);
                        ResultResponceDialog.ShowSucessMessage("Record Updated Successfully");
                        clear();
                    }
                    btnSearch_Click(sender, e);
                    btnUpdateStore.Visibility = Visibility.Hidden;
                    btnAddStoreName.Visibility = Visibility.Visible;
                }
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
                storeEntity = new StoreEntity();
                StoreEntity row = dgStore.SelectedItem as StoreEntity;

                if (res != null || row.StoreId > 0)
                {
                    long res = blStore.DeleteCompany(row.StoreId);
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



        private void clear()
        {
            txtStoreName.Text = "";
            txtstoreDescription.Text = "";
            comboStoreStatus.Text = "";

        }


        public bool Validation()
        {
            bool isValidate = false;

            if (string.IsNullOrEmpty(txtStoreName.Text))
            {

                ResultResponceDialog.ShowWarningMessage("Please Enter Store Name");
                txtStoreName.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtstoreDescription.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Store Description");
                txtstoreDescription.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(comboStoreStatus.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Status");
                comboStoreStatus.Focus();
                return isValidate;
            }

            isValidate = true;
            return isValidate;

        }

    }
}

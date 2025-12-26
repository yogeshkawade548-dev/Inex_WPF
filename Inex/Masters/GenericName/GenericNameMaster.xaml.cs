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

namespace Inex.Masters.Inventory.GenericName
{

    public partial class GenericNameMaster : Window
    {
        string res;
        GenericEntity genericEntity;
        BLGeneric blGeneric = null;

        public GenericNameMaster()
        {
            InitializeComponent();
        }

        private void btnAddGenericName_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {

                    blGeneric = new BLGeneric();
                    genericEntity = new GenericEntity();
                    genericEntity.GenericName = txtGenericName.Text;
                    genericEntity.GenericDiscription = txtDescription.Text;
                    genericEntity.GenericStatus = comboStatus.Text;
                    blGeneric.AddUpdateGeneric(genericEntity);
                    ResultResponceDialog.ShowSucessMessage("Record Added Successfully");
                    clear();
                }
                else
                {
                    ResultResponceDialog.ShowWarningMessage("Unable to Perform Opration!");
                }
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
            btnSearch_Click(sender, e);
        }

      

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                blGeneric = new BLGeneric();
                genericEntity = new GenericEntity();
                genericEntity.GenericName = txtGeneName.Text;
                genericEntity.GenericDiscription = txtCompDescription.Text;
                genericEntity.GenericStatus = txtCompStatus.Text;
                dgGeneric.ItemsSource = blGeneric.ShowGenericDetails(genericEntity);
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
                GenericEntity row = dgGeneric.SelectedItem as GenericEntity;
                if (row != null)
                {
                    txtGenericName.Text = row.GenericName;
                    txtDescription.Text = row.GenericDiscription;
                    comboStatus.Text = row.GenericStatus;
                }
                btnAddGenericName.Visibility = Visibility.Hidden;
                btnUpdate.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {

                    blGeneric = new BLGeneric();
                    genericEntity = new GenericEntity();
                    GenericEntity row = dgGeneric.SelectedItem as GenericEntity;

                    genericEntity.GenericName = txtGenericName.Text;
                    genericEntity.GenericDiscription = txtDescription.Text;
                    genericEntity.GenericStatus = comboStatus.Text;

                    if (res != null || row.GenericId > 0)
                    {
                        genericEntity.GenericId = row.GenericId;
                        blGeneric.UpdateGeneric(genericEntity);
                        ResultResponceDialog.ShowSucessMessage("Record Updated Successfully");
                        clear();
                    }
                    btnSearch_Click(sender, e);
                    btnUpdate.Visibility = Visibility.Hidden;
                    btnAddGenericName.Visibility = Visibility.Visible;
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
                genericEntity = new GenericEntity();
                GenericEntity row = dgGeneric.SelectedItem as GenericEntity;
                if (res != null || row.GenericId > 0)
                {
                    long res = blGeneric.DeleteGeneric(row.GenericId);
                    ResultResponceDialog.ShowSucessMessage("Record Deleted Successfully");
                   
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
            txtGenericName.Text = "";
            txtDescription.Text = "";
            comboStatus.Text = "";
            txtGeneName.Text = "";
            txtCompDescription.Text = "";
            txtCompStatus.Text = "";
        }


        public bool Validation()
        {
            bool isValidate = false;

            if (string.IsNullOrEmpty(txtGenericName.Text))
            {

                ResultResponceDialog.ShowWarningMessage("Please Enter Generic Name");
                txtGenericName.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtDescription.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter description");
                txtDescription.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(comboStatus.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Select Status");
                comboStatus.Focus();
                return isValidate;
            }
            isValidate = true;
            return isValidate;
        }


    }
}

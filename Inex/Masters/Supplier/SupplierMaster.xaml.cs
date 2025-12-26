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

namespace Inex.Masters.Inventory.Supplier
{

    public partial class SupplierMaster : Window
    {
        string res;
        SupplierEntity supplierEntity;
        BLSupplier blSupplier = null;
        public SupplierMaster()
        {
            InitializeComponent();
        }

        private void btnAddNew_Click(object sender, RoutedEventArgs e)
        {
            addSupplier addNew = new addSupplier();
            addNew.WindowState = WindowState.Normal;
            addNew.Show();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                blSupplier = new BLSupplier();
                supplierEntity = new SupplierEntity();
                supplierEntity.SupplierName = txtSupplierName.Text;
                supplierEntity.ContactPerson = txtContactPerson.Text;
                supplierEntity.MobileNo = txtMobileNo.Text;
                supplierEntity.PartyPAN = txtPartyPan.Text;
                supplierEntity.ShortName = txtShortName.Text;
                supplierEntity.DrugLicNo = txtDrugLicNo.Text;
                supplierEntity.phoneNo = txtPhoneNo.Text;
                supplierEntity.PartyGSTIN = txtPartyGSTIN.Text;
                dgSupplier.ItemsSource = blSupplier.ShowSupplierDetails(supplierEntity);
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
                SupplierEntity row = dgSupplier.SelectedItem as SupplierEntity;
                if (row != null)
                {
                    
                    addSupplier addSupplier = new addSupplier();
                    addSupplier.WindowState = WindowState.Normal;
                    addSupplier.Show();
                    addSupplier.txtSupplierName.Text = row.SupplierName;
                    addSupplier.txtShortName.Text = row.ShortName;
                    addSupplier.txtContactPerson.Text = row.ContactPerson;
                    addSupplier.txtMobileNo.Text = row.MobileNo;
                    addSupplier.txtEmailId.Text = row.EmailId;
                    addSupplier.txtPhoneNo.Text = row.phoneNo;
                    addSupplier.txtFaxNo.Text = row.FaxNo;
                    addSupplier.txtPartyMST.Text = row.PartyMST;
                    addSupplier.TxtPartyCST.Text = row.PartyCST;
                    addSupplier.txtPartySVC.Text = row.PartySVC;
                    addSupplier.txtPartyGSTIN.Text = row.PartyGSTIN;
                    addSupplier.txtDrugLicNo.Text = row.DrugLicNo;
                    addSupplier.txtPartyPan.Text = row.PartyPAN;
                    addSupplier.txtAddress.Text = row.Address;
                    addSupplier.comboState.Text = row.State;
                    addSupplier.comboDistrict.Text = row.District;
                    addSupplier.txtCity.Text = row.City;
                    addSupplier.comboStateCode.Text = row.StateCode;
                    addSupplier.comboCountry.Text = row.Country;
                    addSupplier.txtPinCode.Text = row.Pin;
                    addSupplier.btnSave.Visibility = Visibility.Hidden;
                    addSupplier.btnUpdate.Visibility = Visibility.Visible;
                }
                else
                {
                    //ClearFields();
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
                supplierEntity = new SupplierEntity();
                SupplierEntity row = dgSupplier.SelectedItem as SupplierEntity;

                if (res != null || row.SupplierId > 0)
                {
                    long res = blSupplier.DeleteSupplier(row.SupplierId);
                    ResultResponceDialog.ShowSucessMessage("Record Deleted Successfully");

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

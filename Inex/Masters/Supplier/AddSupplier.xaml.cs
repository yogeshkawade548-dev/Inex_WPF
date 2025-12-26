using Inex.Business;
using Inex.Common;
using Inex.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

    public partial class addSupplier : Window
    {
        string res;
        SupplierEntity supplierEntity;
        BLSupplier blSupplier = null;
        public addSupplier()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {
                    blSupplier = new BLSupplier();
                    supplierEntity = new SupplierEntity();
                   supplierEntity.SupplierName = txtSupplierName.Text;
                   supplierEntity.ShortName = txtShortName.Text;
                   supplierEntity.ContactPerson = txtContactPerson.Text;
                   supplierEntity.MobileNo = txtMobileNo.Text;
                   supplierEntity.EmailId = txtEmailId.Text;
                   supplierEntity.phoneNo = txtPhoneNo.Text;
                   supplierEntity.FaxNo = txtFaxNo.Text;
                    supplierEntity.PartyMST = txtPartyMST.Text;
                    supplierEntity.PartyCST = TxtPartyCST.Text;
                    supplierEntity.PartySVC = txtPartySVC.Text;
                    supplierEntity.PartyGSTIN = txtPartyGSTIN.Text;
                    supplierEntity.DrugLicNo = txtDrugLicNo.Text;
                    supplierEntity.PartyPAN = txtPartyPan.Text;
                    supplierEntity.Address = txtAddress.Text;
                    supplierEntity.State = comboState.Text;
                    supplierEntity.District = comboDistrict.Text;
                    supplierEntity.City = txtCity.Text;
                   supplierEntity.StateCode = comboStateCode.Text;
                    supplierEntity.Country = comboCountry.Text;
                    supplierEntity.Pin = txtPinCode.Text;
                    blSupplier.AddSupplier(supplierEntity);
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

        }


        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {
                    SupplierMaster supplier = new SupplierMaster();
                    blSupplier = new BLSupplier();
                    supplierEntity = new SupplierEntity();
                    SupplierEntity row = supplier.dgSupplier.SelectedItem as SupplierEntity;
                    
                    supplierEntity.SupplierName = txtSupplierName.Text;
                    supplierEntity.ShortName = txtShortName.Text;
                    supplierEntity.ContactPerson = txtContactPerson.Text;
                    supplierEntity.MobileNo = txtMobileNo.Text;
                    supplierEntity.EmailId = txtEmailId.Text;
                    supplierEntity.phoneNo = txtPhoneNo.Text;
                    supplierEntity.FaxNo = txtFaxNo.Text;
                    supplierEntity.PartyMST = txtPartyMST.Text;
                    supplierEntity.PartyCST = TxtPartyCST.Text;
                    supplierEntity.PartySVC = txtPartySVC.Text;
                    supplierEntity.PartyGSTIN = txtPartyGSTIN.Text;
                    supplierEntity.DrugLicNo = txtDrugLicNo.Text;
                    supplierEntity.PartyPAN = txtPartyPan.Text;
                    supplierEntity.Address = txtAddress.Text;
                    supplierEntity.State = comboState.Text;
                    supplierEntity.District = comboDistrict.Text;
                    supplierEntity.City = txtCity.Text;
                    supplierEntity.StateCode = comboStateCode.Text;
                    supplierEntity.Country = comboCountry.Text;
                    supplierEntity.Pin = txtPinCode.Text;

                    if (res != null || row.SupplierId > 0)
                    {
                        supplierEntity.SupplierId = row.SupplierId;
                        blSupplier.UpdateSupplier(supplierEntity);
                        ResultResponceDialog.ShowSucessMessage("Record Updated Successfully");
                        clear();
                    }
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        private void clear()
        {
            txtSupplierName.Text = "";
            txtShortName.Text = "";
            txtContactPerson.Text = "";
            txtMobileNo.Text = "";
            txtEmailId.Text = "";
            txtPhoneNo.Text = "";
            txtFaxNo.Text = "";
            txtPartyMST.Text = "";
            TxtPartyCST.Text = "";
            txtPartySVC.Text = "";
            txtPartyGSTIN.Text = "";
            txtDrugLicNo.Text = "";
            txtPartyPan.Text = "";
            txtAddress.Text = "";
            comboState.Text = "";
            comboDistrict.Text = "";
            txtCity.Text = "";
            comboStateCode.Text = "";
            comboCountry.Text = "";
            txtPinCode.Text = "";
        }


        public bool Validation()
        {
            bool isValidate = false;

            if (!Regex.IsMatch(txtSupplierName.Text, "^[a-zA-Z]*$"))
            {

                ResultResponceDialog.ShowWarningMessage("Please Enter Company Name");
                txtSupplierName.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtShortName.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Short Name");
                txtShortName.Focus();
                return isValidate;
            }


            else if (string.IsNullOrEmpty(txtContactPerson.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Contact Person");
                txtContactPerson.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtMobileNo.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Mobile No.");
                txtMobileNo.Focus();
                return isValidate;
            }



            else if (!Regex.IsMatch(txtEmailId.Text, @"^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$"))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Email");
                txtEmailId.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtPhoneNo.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Phone No.");
                txtPhoneNo.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtFaxNo.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter FAX No.");
                txtFaxNo.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtPartyMST.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter PartyMST");
                txtPartyMST.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(TxtPartyCST.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter PartyCST");
                TxtPartyCST.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtPartySVC.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter PartySVC");
                txtPartySVC.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtPartyGSTIN.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter GSTIN");
                txtPartyGSTIN.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtDrugLicNo.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter DrugLicNo.");
                txtDrugLicNo.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtPartyPan.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter PartyPAN");
                txtPartyPan.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtAddress.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Address");
                txtAddress.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(comboState.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter State");
                comboState.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(comboDistrict.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter District");
                comboDistrict.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtCity.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter City");
                txtCity.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(comboStateCode.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter StateCode");
                comboStateCode.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(comboCountry.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Country");
                comboCountry.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtPinCode.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter PinCode");
                txtPinCode.Focus();
                return isValidate;
            }



            isValidate = true;
            return isValidate;

        }

        private void txtContactPerson_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!(e.Key >= Key.A && e.Key <= Key.Z || e.Key == Key.Space || e.Key == Key.Back || e.Key == Key.Tab || e.Key == Key.Delete))
            {
                e.Handled = true;
            }
        }

        private void txtMobileNo_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!(e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9 || e.Key >= Key.D0 && e.Key <= Key.D9 || e.Key == Key.Back || e.Key == Key.Tab || e.Key == Key.Delete))
            {
                e.Handled = true;
            }
            else if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
            {
                e.Handled = true;
            }

            if ((sender as TextBox).Text.Length > 13)
            {
                e.Handled = true;
            }
        }

        private void txtPartyMST_KeyDown(object sender, KeyEventArgs e)
        {
            if (!(e.Key >= Key.A && e.Key <= Key.Z || e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9 || e.Key >= Key.D0 && e.Key <= Key.D9 ||
              e.Key == Key.Space || e.Key == Key.Back || e.Key == Key.Tab || e.Key == Key.Delete))
            {
                e.Handled = true;
            }
        }

        private void txtPartyPan_KeyDown(object sender, KeyEventArgs e)
        {
            if (!(e.Key >= Key.A && e.Key <= Key.Z || e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9 || e.Key >= Key.D0 && e.Key <= Key.D9 ||
               e.Key == Key.Space || e.Key == Key.Back || e.Key == Key.Tab || e.Key == Key.Delete))
            {
                e.Handled = true;
            }
            else if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
            {
                e.Handled = true;
            }
        }

    }
}

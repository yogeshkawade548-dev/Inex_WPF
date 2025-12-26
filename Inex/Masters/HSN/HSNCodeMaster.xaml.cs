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

namespace Inex.Masters.Inventory.HSN
{

    public partial class HSNCodeMaster : Window
    {
        string res;
        HSNCodeEntity hsnEntity;
        BLHSNCode blhsnCode = null;

        public HSNCodeMaster()
        {
            InitializeComponent();
        }

        private void btnAddHSNCode_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {

                    blhsnCode = new BLHSNCode();
                    hsnEntity = new HSNCodeEntity();
                    hsnEntity.HSNCode = txtHSNCode.Text;
                    hsnEntity.HSNDescription = txtHSNDescription.Text;
                    hsnEntity.GSTPercent = txtGSTPercent.Text;
                    hsnEntity.HSNStatus = comboHSNStatus.Text;
                    blhsnCode.AddHSNCode(hsnEntity);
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
                blhsnCode = new BLHSNCode();
                hsnEntity = new HSNCodeEntity();
                hsnEntity.HSNCode = txtHsnCode.Text;
                hsnEntity.HSNDescription = txtHSNDescri.Text;
                hsnEntity.GSTPercent = txtGstPercent.Text;
                hsnEntity.HSNStatus = txtHsnStatus.Text;
                dgHSNCode.ItemsSource = blhsnCode.ShowHSNDetails(hsnEntity);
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
                HSNCodeEntity row = dgHSNCode.SelectedItem as HSNCodeEntity;
                if (row != null)
                {
                    txtHSNCode.Text = row.HSNCode;
                    txtHSNDescription.Text = row.HSNDescription;
                    txtGSTPercent.Text = row.GSTPercent;
                    comboHSNStatus.Text = row.HSNStatus;
                }
                btnAddHSNCode.Visibility = Visibility.Hidden;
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
                    blhsnCode = new BLHSNCode();
                    hsnEntity = new HSNCodeEntity();
                    HSNCodeEntity row = dgHSNCode.SelectedItem as HSNCodeEntity;
                    hsnEntity.HSNCode = txtHSNCode.Text;
                    hsnEntity.HSNDescription = txtHSNDescription.Text;
                    hsnEntity.GSTPercent = txtGSTPercent.Text;
                    hsnEntity.HSNStatus = comboHSNStatus.Text;
                    if (res != null || row.HSNCodeId > 0)
                    {
                        hsnEntity.HSNCodeId = row.HSNCodeId;
                        blhsnCode.UpdateHSNCode(hsnEntity);
                        ResultResponceDialog.ShowSucessMessage("Record Updated Successfully");
                        clear();
                    }
                    btnSearch_Click(sender, e);
                    btnUpdate.Visibility = Visibility.Hidden;
                    btnAddHSNCode.Visibility = Visibility.Visible;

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
                hsnEntity = new HSNCodeEntity();
                HSNCodeEntity row = dgHSNCode.SelectedItem as HSNCodeEntity;
                if (res != null || row.HSNCodeId > 0)
                {
                    long res = blhsnCode.DeleteHSN(row.HSNCodeId);
                    ResultResponceDialog.ShowSucessMessage("Record Deleted Successfully");
                }
                else
                {
                    ResultResponceDialog.ShowWarningMessage("Record is already in Use");
                }
                btnSearch_Click(sender,e);
            }
        }

        private void txtGSTPercent_KeyDown(object sender, KeyEventArgs e)
        {
            if (!(e.Key >= Key.NumPad0 && e.Key <= Key.NumPad9 || e.Key >= Key.D0 && e.Key <= Key.D9 ||
                e.Key == Key.Back || e.Key == Key.Tab || e.Key == Key.Delete || e.Key == Key.Decimal))
            {
                e.Handled = true;
            }
            else if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift)
            {
                e.Handled = true;
            }
        }

        private void clear()
        {
            txtHSNCode.Text = "";
            txtHSNDescription.Text = "";
            txtGSTPercent.Text = "";
            comboHSNStatus.Text = "";
            txtHsnCode.Text = "";
            txtHSNDescri.Text = "";
            txtGstPercent.Text = "";
            txtHsnStatus.Text = "";
        }

        public bool Validation()
        {
            bool isValidate = false;
            if (string.IsNullOrEmpty(txtHSNCode.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter HSNCode");
                txtHSNCode.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtHSNDescription.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter description");
                txtHSNDescription.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtGSTPercent.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter GSTPercent");
                txtGSTPercent.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(comboHSNStatus.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Select Status");
                comboHSNStatus.Focus();
                return isValidate;
            }
            isValidate = true;
            return isValidate;
        }
    }
}

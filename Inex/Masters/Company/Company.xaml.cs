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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Inex.Masters.Inventory.Company
{
  
    public partial class Company : Window
    {
        string res;
        CompanyEntity compEntity;
        BLCompany blComp = null;
        public Company()
        {
            InitializeComponent();
        }


        private void btnAddCompany_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {
                    blComp = new BLCompany();
                    compEntity = new CompanyEntity();
                   
                    compEntity.CompanyName = txtCompanyName.Text;
                    compEntity.CompanyDiscription = txtDescription.Text;
                    compEntity.CompanyStatus = comboStatus.Text;
                    blComp.AddCompany(compEntity);
                    ResultResponceDialog.ShowSucessMessage("Record Added Successfully");
                    clear();
                }
                else
                {
                    ResultResponceDialog.ShowWarningMessage("Unable to Perform Opration!");
                }
                btnSearch_Click( sender, e);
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
                blComp = new BLCompany();
                compEntity = new CompanyEntity();
                compEntity.CompanyName = txtCompName.Text;
                compEntity.CompanyDiscription = txtCompDescription.Text;
                compEntity.CompanyStatus = txtCompStatus.Text;
                dgCompany.ItemsSource = blComp.ShowCompDetails(compEntity);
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
                CompanyEntity row = dgCompany.SelectedItem as CompanyEntity;
                if (row != null)
                {
                    txtCompanyName.Text = row.CompanyName;
                    txtDescription.Text = row.CompanyDiscription;
                    comboStatus.Text = row.CompanyStatus;
                }
                btnAddUpdateCompany.Visibility = Visibility.Hidden;
                btnUpdateCompany.Visibility = Visibility.Visible;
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
                compEntity = new CompanyEntity();
                CompanyEntity row = dgCompany.SelectedItem as CompanyEntity;

                if (res != null || row.CompanyId > 0)
                {
                    long res = blComp.DeleteCompany(row.CompanyId);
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
            txtCompanyName.Text = "";
            txtDescription.Text = "";
            comboStatus.Text = "";

        }


        public bool Validation()
        {
            bool isValidate = false;

            if (string.IsNullOrEmpty(txtCompanyName.Text))
            {

                ResultResponceDialog.ShowWarningMessage("Please Enter Company Name");
                txtCompanyName.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtDescription.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Company Description");
                txtDescription.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(comboStatus.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Status");
                comboStatus.Focus();
                return isValidate;
            }

            isValidate = true;
            return isValidate;

        }

        private void btnUpdateCompany_Click(object sender, RoutedEventArgs e)
        {
            blComp = new BLCompany();
            compEntity = new CompanyEntity();
            CompanyEntity row = dgCompany.SelectedItem as CompanyEntity;

            compEntity.CompanyName = txtCompanyName.Text;
            compEntity.CompanyDiscription = txtDescription.Text;
            compEntity.CompanyStatus = comboStatus.Text;
            if (res != null || row.CompanyId > 0)
            {
                compEntity.CompanyId = row.CompanyId;
                blComp.UpdateCompany(compEntity);
                ResultResponceDialog.ShowSucessMessage("Record Updated Successfully");
                clear();
            }
            else
            {

            }
            btnSearch_Click(sender, e);
            btnUpdateCompany.Visibility = Visibility.Hidden;
            btnAddUpdateCompany.Visibility = Visibility.Visible;
            btnSearch_Click(sender, e);
        }
    }
}

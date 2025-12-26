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

namespace Inex.Masters.Inventory.UserMaster
{
    
    public partial class AddUser : Window
    {
        string res;
        UserEntity userEntity;
        BLUserMaster blUser = null;

        public AddUser()
        {
            InitializeComponent();
            blUser = new BLUserMaster();
            loadData();
        }

        private void loadData()
        {
            this.ComboSelectRole.DisplayMemberPath = "RoleName";
            this.ComboSelectRole.SelectedValuePath = "RoleId";
            this.ComboSelectRole.ItemsSource = blUser.GetRoleName();

            this.ComboSelectStore.DisplayMemberPath = "StoreName";
            this.ComboSelectStore.SelectedValuePath = "StoreId";
            this.ComboSelectStore.ItemsSource = blUser.GetStoreName();
        }


        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation())
                {
                    blUser = new BLUserMaster();
                    userEntity = new UserEntity();
                    userEntity.FirstName = txtFirstName.Text;
                    userEntity.MiddleName = txtMiddleName.Text;
                    userEntity.LastName = txtLastName.Text;
                    userEntity.LoginName = txtLoginName.Text;
                    userEntity.Password = txtEnterPassword.Text;
                    userEntity.RoleId = (int)ComboSelectRole.SelectedValue;
                    userEntity.StoreId = (int)ComboSelectStore.SelectedValue;
                    blUser.AddUser(userEntity);
                    ResultResponceDialog.ShowSucessMessage("Record Added Successfully");
                    clear();
                    this.Close();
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
                    UserMaster userMaster = new UserMaster();
                    blUser = new BLUserMaster();
                    userEntity = new UserEntity();
                    UserEntity row = userMaster.dgUserMaster.SelectedItem as UserEntity;
                    userEntity.FirstName = txtFirstName.Text;
                    userEntity.MiddleName = txtMiddleName.Text;
                    userEntity.LastName = txtLastName.Text;
                    userEntity.LoginName = txtLoginName.Text;
                    userEntity.Password = txtEnterPassword.Text;
                    userEntity.RoleId = (int)ComboSelectRole.SelectedValue;
                    userEntity.StoreId = (int)ComboSelectStore.SelectedValue;

                    if (res != null || row.UserId > 0)
                    {
                        userEntity.UserId = row.UserId;
                        blUser.UpdateUser(userEntity);
                        ResultResponceDialog.ShowSucessMessage("Record Updated Successfully");
                        clear();
                    }
                }
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void clear()
        {
            txtFirstName.Text = "";
            txtMiddleName.Text = "";
            txtLastName.Text = "";
            txtLoginName.Text = "";
            txtEnterPassword.Text = "";
            ComboSelectRole.Text = "";
            ComboSelectStore.Text = "";
        }


        public bool Validation()
        {
            bool isValidate = false;

            if (string.IsNullOrEmpty(txtFirstName.Text))
            {

                ResultResponceDialog.ShowWarningMessage("Please Enter FirstName");
                txtFirstName.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtMiddleName.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please select MiddleName");
                txtMiddleName.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtLastName.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Select LastName");
                txtLastName.Focus();
                return isValidate;
            }

            else if (string.IsNullOrEmpty(txtLoginName.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter LoginName");
                txtLoginName.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(txtEnterPassword.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Enter Password");
                txtEnterPassword.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(ComboSelectStore.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please select Store");
                ComboSelectStore.Focus();
                return isValidate;
            }
            else if (string.IsNullOrEmpty(ComboSelectRole.Text))
            {
                ResultResponceDialog.ShowWarningMessage("Please Select Role");
                ComboSelectRole.Focus();
                return isValidate;
            }
            isValidate = true;
            return isValidate;

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

      
    }
}

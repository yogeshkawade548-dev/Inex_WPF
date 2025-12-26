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

    public partial class UserMaster : Window
    {
        string res;
        UserEntity userEntity;
        BLUserMaster blUser = null;
        public UserMaster()
        {
            InitializeComponent();
        }

        private void btnAddNew_Click(object sender, RoutedEventArgs e)
        {
            AddUser addNew = new AddUser();
            addNew.WindowState = WindowState.Normal;
            addNew.Show();
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                blUser = new BLUserMaster();
                userEntity = new UserEntity();
                userEntity.FirstName = txtFirstName.Text;
                userEntity.MiddleName = txtMiddleName.Text;
                userEntity.LastName = txtLastName.Text;
                dgUserMaster.ItemsSource = blUser.ShowUserDetails(userEntity);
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
                var abc = dgUserMaster.ItemsSource;
                UserEntity row = dgUserMaster.SelectedItem as UserEntity;
                if (row != null)
                {

                    AddUser addUser = new AddUser();
                    addUser.WindowState = WindowState.Normal;
                    addUser.Show();
                    addUser.txtFirstName.Text = row.FirstName;
                    addUser.txtMiddleName.Text = row.MiddleName;
                    addUser.txtLastName.Text = row.LastName;
                    addUser.txtLoginName.Text = row.LoginName;
                    addUser.txtEnterPassword.Text = row.Password;
                    addUser.ComboSelectStore.SelectedIndex = (int)row.StoreId;
                    addUser.ComboSelectRole.SelectedIndex = (int)row.RoleId;
                    //addUser.ComboSelectRole.SelectedIndex = Convert.ToInt32(userEntity.RoleId);
                    addUser.btnSave.Visibility = Visibility.Hidden;
                    addUser.btnUpdate.Visibility = Visibility.Visible;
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
    }
}

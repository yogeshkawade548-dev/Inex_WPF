using Inex.Common;
using Inex.Inventory.Indent;
using Inex.Inventory.Purchase;
using Inex.Masters.Inventory;
using Inex.Masters.Inventory.Company;
using Inex.Masters.Inventory.GenericName;
using Inex.Masters.Inventory.HSN;
using Inex.Masters.Inventory.Store;
using Inex.Masters.Inventory.SubCatego;
using Inex.Masters.Inventory.Supplier;
using Inex.Masters.Inventory.UserMaster;
using System;
using System.Windows;
using System.Windows.Input;

namespace Inex
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static MainWindow mainWindow = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        public static void HideBusyIndicator()
        {
            mainWindow.Cursor = Cursors.Arrow;
        }
        public static void ShowBusyIndicator()
        {
            mainWindow.Cursor = Cursors.Wait;
      
        }

        private void CompanyItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Company company = new Company();
                company.WindowState = WindowState.Normal;
                company.Show();

            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void SubCateitem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SubCategory subcategory = new SubCategory();
                subcategory.WindowState = WindowState.Normal;
                subcategory.Show();

            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void CategoryItem_Click(object sender,RoutedEventArgs e)
        {
            try
            {
                ItemCategory itemCategory = new ItemCategory();
                itemCategory.WindowState = WindowState.Normal;
                itemCategory.Show();
            }
            catch(Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void GenericName_Click(object sender,RoutedEventArgs e)
        {
            try
            {
                GenericNameMaster genericNameMaster = new GenericNameMaster();
                genericNameMaster.WindowState = WindowState.Normal;
                genericNameMaster.Show();
            }
            catch(Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        private void Item_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ItemMaster itemMaster = new ItemMaster();
                itemMaster.WindowState = WindowState.Normal;
                itemMaster.Show();
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void Supplier_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SupplierMaster supplierMaster = new SupplierMaster();
                supplierMaster.WindowState = WindowState.Normal;
                supplierMaster.Show();
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }
        private void HSNCode_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                HSNCodeMaster hsnCodeMaster = new HSNCodeMaster();
                hsnCodeMaster.WindowState = WindowState.Normal;
                hsnCodeMaster.Show();
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }
        private void Store_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StoreMaster storeMaster = new StoreMaster();
                storeMaster.WindowState = WindowState.Normal;
                storeMaster.Show();
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void UserMaster_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UserMaster userMaster = new UserMaster();
                userMaster.WindowState = WindowState.Normal;
                userMaster.Show();
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void POSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PurchaseOrderSearch purchaseOrderSearch = new PurchaseOrderSearch();
                purchaseOrderSearch.WindowState = WindowState.Normal;
                purchaseOrderSearch.Show();
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void PurchaseOrder_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PurchaseOrder purchaseOrder = new PurchaseOrder();
                purchaseOrder.WindowState = WindowState.Normal;
                purchaseOrder.Show();
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void IndentItemMaster_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IndentItemMaster indentItemMaster = new IndentItemMaster();
                indentItemMaster.WindowState = WindowState.Normal;
                indentItemMaster.Show();
            }
            catch(Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void IndentItemHeaderLookup_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                IndentItemLookUp indentItemLookUp = new IndentItemLookUp();
                indentItemLookUp.WindowState = WindowState.Normal;
                indentItemLookUp.Show();
            }
            catch(Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }
    }
}

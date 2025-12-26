using Inex.Business.Inventory;
using Inex.Common;
using Inex.Common.ENUM;
using Inex.Entity;
using Inex.Entity.Model;
using Syncfusion.UI.Xaml.Grid;
using Syncfusion.UI.Xaml.Grid.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Inex.Inventory.Purchase
{
    public partial class PurchaseOrder : Window
    {
      
        Dictionary<long, decimal> dictTotalAmount = new Dictionary<long, decimal>();
        Dictionary<long, decimal> dictNetAmount = new Dictionary<long, decimal>();
        Dictionary<long, decimal> dictDiscAmount = new Dictionary<long, decimal>();
        Dictionary<long, decimal> dictGSTAmount = new Dictionary<long, decimal>();
         public long PurchaseId { get; set; }
        public bool Verified { get; set; }
        BLPurchaseOrder blPurchase = null;
        PurchaseOrderEntity poEntity = null;

        public PurchaseOrder()
        {
            InitializeComponent();
            blPurchase = new BLPurchaseOrder();
            this.dgPurchaseOrder.RowValidated += dgPurchaseOrder_RowValidated;
            this.dgPurchaseOrder.RowValidating += dgPurchaseOrder_RowValidating;
            try
            {

                this.dgPurchaseOrder.ItemsSource = new List<PurchaseOrderEntity>();

                this.comboStore.DisplayMemberPath = "StoreName";
                this.comboStore.SelectedValuePath = "StoreId";
                this.comboStore.ItemsSource = blPurchase.GetStoreName();

                this.comboSupplier.DisplayMemberPath = "SupplierName";
                this.comboSupplier.SelectedValuePath = "Supplierid";
                this.comboSupplier.ItemsSource = blPurchase.GetSupplierName();

                this.comboItemType.DisplayMemberPath = "ItemTypeName";
                this.comboItemType.SelectedValuePath = "ItemTypeId";
                this.comboItemType.ItemsSource = blPurchase.GetItemTypeName();

                this.comboModeOfPayment.DisplayMemberPath = "ModeOfPayment";
                this.comboModeOfPayment.SelectedValuePath = "PayModeId";
                this.comboModeOfPayment.ItemsSource = blPurchase.GetModeOfPayment();

                this.combolTermOfPayment.DisplayMemberPath = "TermsOfPayment";
                this.combolTermOfPayment.SelectedValuePath = "Id";
                this.combolTermOfPayment.ItemsSource = blPurchase.GetTermsOfPayment();

                this.dgPurchaseOrder.CurrentCellEndEdit += DgPurchaseOrder_CurrentCellEndEdit;
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        string searchString = "";

        private void dgPurchaseOrder_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Tab)
                    return;

                Popup popUP = PopupItemGrid;
                popUP.Height = 200;
                Syncfusion.UI.Xaml.ScrollAxis.RowColumnIndex rci = this.dgPurchaseOrder.SelectionController.CurrentCellManager.CurrentRowColumnIndex;
                var rowline = this.dgPurchaseOrder.GetVisualContainer().ScrollRows.GetVisibleLineAtLineIndex(rci.RowIndex);
                var colline = this.dgPurchaseOrder.GetVisualContainer().ScrollColumns.GetVisibleLineAtLineIndex(rci.ColumnIndex);
                popUP.PlacementTarget = this.dgPurchaseOrder.GetVisualContainer();
                popUP.Placement = PlacementMode.Relative;
                popUP.HorizontalOffset = colline.ClippedOrigin;
                popUP.VerticalOffset = rowline.ClippedOrigin + 25;

                if (rci.ColumnIndex == 2)
                {
                    if (e.Key == Key.Back)
                    {
                        if (searchString.Length != 0)
                            searchString = searchString.Remove(searchString.Length - 1);
                    }

                    if (e.Key == Key.Down)
                    {
                        popUP.IsOpen = true;
                        dgDataGridItem.Focus();
                    }

                    if ((e.Key >= Key.A) && (e.Key <= Key.Z) || (e.Key == Key.Back))
                    {
                        if (e.Key != Key.Back)
                        {
                            searchString += e.Key;
                        }
                        if (searchString.Length >= 2)
                        {
                            if (popUP.IsOpen)
                            {
                                dgDataGridItem.ItemsSource = blPurchase.GetItemName(searchString);
                            }
                            else
                            {
                                popUP.IsOpen = true;
                                dgDataGridItem.ItemsSource = blPurchase.GetItemName(searchString);
                            }
                        }
                    }
                    else
                    {
                        searchString = "";
                    }
                }
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        PurchaseOrderEntity popupSelectedItem = null;
        private void sfDataGridItem_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Key == Key.Enter)
                {
                    if (popupSelectedItem != null)
                    {
                        PurchaseOrderEntity poDetails = blPurchase.GetItemById(popupSelectedItem.ItemId);
                        this.PopupItemGrid.IsOpen = false;
                        var dataRow = this.dgPurchaseOrder.GetRowGenerator().Items.FirstOrDefault(x => x.RowType == RowType.AddNewRow);
                        if (dataRow.RowData != null)
                        {
                            (dataRow.RowData as PurchaseOrderEntity).ItemId = popupSelectedItem.ItemId;
                            (dataRow.RowData as PurchaseOrderEntity).ItemName = popupSelectedItem.ItemName;
                            (dataRow.RowData as PurchaseOrderEntity).PurchaseRate = popupSelectedItem.PurchaseRate;
                            (dataRow.RowData as PurchaseOrderEntity).GST = popupSelectedItem.GST;
                            (dataRow.RowData as PurchaseOrderEntity).HSNCode = popupSelectedItem.HSNCode;

                            this.dgPurchaseOrder.Focus();
                            var rci = dgPurchaseOrder.SelectionController.CurrentCellManager.CurrentRowColumnIndex;
                            this.dgPurchaseOrder.MoveCurrentCell(new Syncfusion.UI.Xaml.ScrollAxis.RowColumnIndex(rci.RowIndex, 4));
                        }
                    }
                }
                else
                {
                    popupSelectedItem = this.dgDataGridItem.SelectedItem as PurchaseOrderEntity;
                }
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        //Row Calculation
    
        private void DgPurchaseOrder_CurrentCellEndEdit(object sender, CurrentCellEndEditEventArgs e)
        {
            try
            {
                var rowGenerator = this.dgPurchaseOrder.GetRowGenerator() as RowGenerator;
                var dataRow = rowGenerator.Items.FirstOrDefault(row => ((row.RowIndex) == e.RowColumnIndex.RowIndex));

                PurchaseOrderEntity objInvPODetails = (PurchaseOrderEntity)dataRow.RowData;
                decimal totalAmount = 0;
                decimal totalGST = 0;
                decimal totalDiscount = 0;
                decimal netAmount = 0;
                if (objInvPODetails.POQuantity != 0)
                {
                    long OrderedQty = (long)objInvPODetails.POQuantity;
                    decimal purchaseRate = Convert.ToDecimal(objInvPODetails.PurchaseRate);
                    (dataRow.RowData as PurchaseOrderEntity).TotalAmt = purchaseRate * OrderedQty;
                    (dataRow.RowData as PurchaseOrderEntity).NetAmt = purchaseRate * OrderedQty;
                }
                if (objInvPODetails.DiscountInPer != 0 && objInvPODetails.NetAmt != null)
                {
                    long Discount = (long)objInvPODetails.DiscountInPer;
                    netAmount = (decimal)objInvPODetails.NetAmt;
                    totalDiscount = (netAmount * Discount) / 100;
                    (dataRow.RowData as PurchaseOrderEntity).NetAmt = (netAmount - totalDiscount);
                    (dataRow.RowData as PurchaseOrderEntity).DiscountAmt = totalDiscount;
                }

                if (objInvPODetails.GST != 0 && objInvPODetails.NetAmt != null)
                {
                    long gstPercent = (long)objInvPODetails.GST;
                    netAmount = (decimal)objInvPODetails.NetAmt;
                    totalGST = (netAmount * gstPercent) / 100;
                    (dataRow.RowData as PurchaseOrderEntity).NetAmt = (netAmount + totalGST);
                    (dataRow.RowData as PurchaseOrderEntity).GSTAmt = totalGST;
                }
              
                fnCalculateValuesForPO(objInvPODetails);
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        private void fnCalculateValuesForPO(PurchaseOrderEntity data)
        {
            try
            {
                if (data.POQuantity > 0)
                {
                    decimal totalGSTAmount = 0;
                    dictGSTAmount.TryGetValue(data.ItemId, out totalGSTAmount);
                    totalGSTAmount = data.GSTAmt != null ? (decimal)data.GSTAmt : 0;
                    dictGSTAmount[data.ItemId] = totalGSTAmount;

                    decimal totalDiscAmount = 0;
                    dictDiscAmount.TryGetValue(data.ItemId, out totalDiscAmount);
                    totalDiscAmount = data.DiscountAmt;
                    dictDiscAmount[data.ItemId] = totalDiscAmount;

                    decimal totalNetAmount = 0;
                    dictNetAmount.TryGetValue(data.ItemId, out totalNetAmount);
                    totalNetAmount = data.NetAmt != null ? (decimal)data.NetAmt : 0;
                    dictNetAmount[data.ItemId] = totalNetAmount;

                    decimal totalAmount = 0;
                    dictTotalAmount.TryGetValue(data.ItemId, out totalAmount);
                    totalAmount = data.TotalAmt != null ? (decimal)data.TotalAmt : 0;
                    dictTotalAmount[data.ItemId] = totalAmount;
                }

                this.txtDiscAmt.Text = dictDiscAmount.Count > 0 ? Convert.ToString(Math.Round(dictDiscAmount.Sum(x => x.Value), 2)) : "";
                this.txtGSTAmt.Text = dictGSTAmount.Count > 0 ? Convert.ToString(Math.Round(dictGSTAmount.Sum(x => x.Value), 2)) : "";
                this.txtNetAmount.Text = dictNetAmount.Count > 0 ? Convert.ToString(Math.Round(dictNetAmount.Sum(x => x.Value), 2)) : "";
                this.txtTotalAmount.Text = dictTotalAmount.Count > 0 ? Convert.ToString(Math.Round(dictTotalAmount.Sum(x => x.Value), 2)) : "";
            }
            catch(Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        void dgPurchaseOrder_RowValidated(object sender, RowValidatedEventArgs args)
        {
            var addNewRowController = this.dgPurchaseOrder.GetAddNewRowController();

            try
            {
                var data = args.RowData as PurchaseOrderEntity;
                fnCalculateValuesForPO(data);
            }
            catch (Exception ex)
            {
                addNewRowController.CancelAddNew();
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void dgPurchaseOrder_RowValidating(object sender, Syncfusion.UI.Xaml.Grid.RowValidatingEventArgs e)
        {
            try
            {

                var data = e.RowData as PurchaseOrderEntity;

                if (data.ItemId != 0)
                {
                    if (data.POQuantity == 0)
                    {
                        MessageBox.Show("Ordered qty should not be null or Zero.", "OrderedQuantity");
                    }

                    //if (data.PurRate == 0)
                    //{
                    //    MessageBox.Show("Purchase Rate should not be null or zero.", "PurchaseRate");
                    //}
                }
                //else
                //{
                //    MessageBox.Show("Item should not be null or zero.", "ItemId");
                //}


            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

       



        void dgPurchaseOrder_CurrentCellDropDownSelectionChanged(object sender, CurrentCellDropDownSelectionChangedEventArgs args)
        {
            try
            {
                var rowIndex = args.RowColumnIndex.RowIndex;
                SearchItemList Item = args.SelectedItem as SearchItemList;
                PurchaseOrderEntity poDetails = blPurchase.GetItemById(Item.ItemId);
                if (this.dgPurchaseOrder.View.IsAddingNew)
                {
                    var rowGenerator = this.dgPurchaseOrder.GetRowGenerator() as RowGenerator;
                    var dataRow = rowGenerator.Items.FirstOrDefault(row => ((row.RowIndex) == args.RowColumnIndex.RowIndex));
                    (dataRow.RowData as PurchaseOrderEntity).PurRate = Item.PurchaseRate;
                    (dataRow.RowData as PurchaseOrderEntity).GSTInPer = Item.GSTPercent;
                    (dataRow.RowData as PurchaseOrderEntity).UOMName = Item.UOM;
                }
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        private void txtTotalAmount_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            string input = (sender as TextBox).Text;
            if ((input.Contains(".")) && e.Key == Key.Decimal && (e.Key != Key.Back))
            {
                e.Handled = true;
            }
            else if (!Regex.IsMatch(input, "^[.][0-9]|^[0-9]*[.]{0,1}[0-9]*$"))
            {
                if (e.Key != Key.Back)
                {
                    e.Handled = true;
                }
            }
        }

        private void txtNetAmount_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtNetAmount.Text != string.Empty)
            {
                double value = Convert.ToDouble(txtNetAmount.Text);
                value = (Int64)Math.Round(value);
                txtNetAmount.Text = value.ToString();

            }
        }


        public bool Validation()
        {
            try
            {
                if ((comboStore.SelectedValue == null))
                {
                    ResultResponceDialog.ShowWarningMessage("Select Store");
                    comboStore.Focus();
                    return false;
                }
                //else if ((comboSupplier.SelectedValue == null))
                //{
                //    ResultResponceDialog.ShowWarningMessage("Select Supplier");
                //    comboSupplier.Focus();
                //    return false;
                //}

                else if ((comboModeOfPayment.SelectedValue == null))
                {
                    ResultResponceDialog.ShowWarningMessage("Select Mode of payment");
                    comboModeOfPayment.Focus();
                    return false;
                }
                else if ((combolTermOfPayment.SelectedValue == null))
                {
                    ResultResponceDialog.ShowWarningMessage("Select Term Of Payment");
                    combolTermOfPayment.Focus();
                    return false;
                }
                else if ((comboTaxNature.SelectedValue == null))
                {
                    ResultResponceDialog.ShowWarningMessage("Select tax Nature");
                    comboTaxNature.Focus();
                    return false;
                }
                else if (string.IsNullOrEmpty(datePicker.Text))
                {
                    ResultResponceDialog.ShowWarningMessage("Select Delivery Date");
                    datePicker.Focus();
                    return false;
                }
                else if (string.IsNullOrEmpty(PODatePicker.Text))
                {
                    ResultResponceDialog.ShowWarningMessage("Select PO receipt Date");
                    PODatePicker.Focus();
                    return false;
                }
                else
                    return true;
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
                return false;
            }

        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ClearFields();
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        public void ClearFields()
        {
            btnSave.Content = "Save";
            btnSave.IsEnabled = true;
            PurchaseId = 0;
            dictDiscAmount.Clear();
            dictGSTAmount.Clear();
            dictNetAmount.Clear();
            dictTotalAmount.Clear();
            comboStore.SelectedIndex = -1;
            comboSupplier.SelectedIndex = -1;
            comboItemType.SelectedIndex = -1;
            comboModeOfPayment.SelectedIndex = -1;
            combolTermOfPayment.SelectedIndex = -1;
            comboTaxNature.SelectedIndex = -1;
            txtPoReceiptNO.Text = "";
            datePicker.Text = "";
            PODatePicker.Text = "";
            rdoGRNTypeNormal.IsChecked = true;
            rdoPOTypeDirect.IsChecked = true;
            txtDiscAmt.Text = "";
            txtGSTAmt.Text = "";
            txtNetAmount.Text = "";
            txtTotalAmount.Text = "";
      
            dgPurchaseOrder.ItemsSource = new List<PurchaseOrderEntity>();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Close();
           
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {

                if (Validation())
                {
                    btnSave.IsEnabled = false;
                    string result = "";
                    bool isCheck = true;
                    //Get Grid Row Data
                    List<PODetails> lstPODetails = new List<PODetails>();
                    //foreach (var item in this.dgPurchaseOrder.View.Records.View.SourceCollection)
                    foreach (var item in this.dgPurchaseOrder.View.Records)
                    {
                        PODetails objPoDetail = new PODetails();
                        objPoDetail = item.Data as PODetails;
                        lstPODetails.Add(objPoDetail);
                    }

                    if (lstPODetails.Count > 0)
                    {
                        PurchaseOrderEntity poHeader = new PurchaseOrderEntity();
                        poHeader.GSTAmt = string.IsNullOrEmpty(txtGSTAmt.Text) ? 0 : decimal.Parse(txtGSTAmt.Text);
                        poHeader.NetAmt = string.IsNullOrEmpty(txtNetAmount.Text) ? 0 : decimal.Parse(txtNetAmount.Text);
                        poHeader.DiscountAmt = string.IsNullOrEmpty(txtDiscAmt.Text) ? 0 : decimal.Parse(txtDiscAmt.Text);
                        poHeader.TotalAmt = string.IsNullOrEmpty(txtTotalAmount.Text) ? 0 : decimal.Parse(txtTotalAmount.Text);

                        if (comboTaxNature.SelectedValue != null)
                        {
                            poHeader.TaxNature = Convert.ToString(comboTaxNature.SelectedValue);
                        }
                        if (combolTermOfPayment.SelectedValue != null)
                        {
                            poHeader.TermsOfPayment = Convert.ToString(combolTermOfPayment.SelectedValue);
                        }
                        if (comboModeOfPayment.SelectedValue != null)
                        {
                            poHeader.ModeOfPayment = Convert.ToString(comboModeOfPayment.SelectedValue);
                        }
                        if (comboStore.SelectedValue != null)
                        {
                            poHeader.StoreId = (int)comboStore.SelectedValue;
                        }
                        if (comboSupplier.SelectedValue != null)
                        {
                            poHeader.SupplierId = (int)comboSupplier.SelectedValue;
                        }

                        if (rdoPOTypeDirect.IsChecked == true)
                        {
                            poHeader.POType = Convert.ToString(POtype.Direct);
                        }
                        else if (rdoPOTypeQuotation.IsChecked == true)
                        {
                            poHeader.POType = Convert.ToString(POtype.Quotation);
                        }
                        else
                        {
                            poHeader.POType = Convert.ToString(POtype.Requisition);
                        }

                        ReturnResult returnResult = new ReturnResult();
                        if (PurchaseId > 0)
                        {
                            poHeader.POId = PurchaseId;
                            returnResult = blPurchase.AddUpdatePurchaseOrder(poHeader, lstPODetails, ActionFlag.Update);
                        }
                        else
                        {
                            poHeader.POId = 0;
                            returnResult = blPurchase.AddUpdatePurchaseOrder(poHeader, lstPODetails);
                        }
                        if (returnResult.ReturnValue != null)
                        {
                            txtPoReceiptNO.Text = returnResult.ReturnValue;
                            ResultResponceDialog.ShowSucessMessage("Save Successfully Using PO No." + returnResult.ReturnValue);

                        }

                        else
                        {
                            btnSave.IsEnabled = true;
                        }
                       // ClearFields();
                    }
                    else
                    {
                        ResultResponceDialog.ShowWarningMessage("You Cannot Save Empty Material List...!");
                    }





                    //blPurchase = new BLPurchaseOrder();
                    //poEntity = new PurchaseOrderEntity();
                    //poEntity.StoreName = comboStore.Text;
                    //poEntity.SupplierName = comboSupplier.Text;
                    //poEntity.ItemTypeName = comboItemType.Text;
                    //poEntity.ModeOfPayment = comboModeOfPayment.Text;
                    //poEntity.TermsOfPayment = combolTermOfPayment.Text;
                    //poEntity.TaxNature = comboTaxNature.Text;
                    //poEntity.DiscountAmt = Convert.ToDecimal(txtDiscAmt.Text);
                    //poEntity.GST = Convert.ToDecimal(txtGSTAmt.Text);
                    //poEntity.TotalAmt = Convert.ToDecimal(txtTotalAmount.Text);
                    //poEntity.NetAmt = Convert.ToDecimal(txtNetAmount.Text);
                    //blPurchase.AddUpdatePurchaseOrder(poEntity);
                    //ResultResponceDialog.ShowSucessMessage("Record Added Successfully");
                    //ClearFields();
                }
            }
            catch(Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void dgPurchaseOrder_LostFocus(object sender, RoutedEventArgs e)
        {
            searchString = "";
        }

        private void btnSearchPO_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            PurchaseOrderSearch poSearch = new PurchaseOrderSearch();
            poSearch.WindowState = WindowState.Normal;
            poSearch.Show();
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
              
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        private void RdoPOTypeDirect_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void comboStore_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}

using Syncfusion.SfSkinManager;
using Syncfusion.Windows.Controls.Notification;
using Syncfusion.Windows.Tools.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace Inex.Common
{
    public class PageBase : Page
    {

        public static TabControlExt MainTab { get; set; }
        public static double CustomHeight { get; set; }
        public static VisualStyles CustomVisualStyle = VisualStyles.Office2010Blue;
        public SfBusyIndicator BusyIndicator = new SfBusyIndicator();

        public void LoadBusyIndicator()
        {
          
            BusyIndicator.BorderBrush = (System.Windows.Media.Brushes.Black);
            this.AddLogicalChild(BusyIndicator);
        }

        public static void SetMainTab(TabControlExt _maintab)
        {
            MainTab = _maintab;
        }

        public static void SetHeight(double height)
        {
            CustomHeight = height;
        }

        /// <summary>
        /// Generic Method to create new tab item to set in TabControlExt
        /// </summary>
        /// <param name="menuObject"></param>
        /// <param name="Header"></param>
        /// 

        public void createNewMenu(object menuObject, string Header)
        {
            try
            {

                TabItemExt objTabItemExt = new TabItemExt();
                objTabItemExt.Header = Header;
                Frame customDesignPageFrame = new Frame();
                customDesignPageFrame.Content = menuObject;
                objTabItemExt.Content = customDesignPageFrame;
                SfSkinManager.SetVisualStyle((PageBase)menuObject, PageBase.CustomVisualStyle);
                var bc = new BrushConverter();
                ((PageBase)menuObject).Background = (System.Windows.Media.Brush)bc.ConvertFrom("#EBF5FB");
                addItemToTabControl(objTabItemExt);


            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }


        /// <summary>
        /// Generic method to add new TabItemExt object to TabControlExt list
        /// </summary>
        /// <param name="objTabItemExt"></param>
        public void addItemToTabControl(TabItemExt objTabItemExt)
        {
            try
            {
                bool result = false;
                int indexPosition = 0;
                foreach (TabItemExt tabItem in MainTab.Items)
                {
                    if (tabItem.Header.ToString().ToLower().Equals(objTabItemExt.Header.ToString().ToLower()))
                    {
                        result = true;
                        break;
                    }
                    indexPosition++;
                }
                if (!result)
                {
                    MainTab.Items.Add(objTabItemExt);
                }
                else
                {
                    MainTab.SelectedIndex = indexPosition;
                }

            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        /// <summary>
        /// Generic Method to remove added item tab from TabControlExt list 
        /// </summary>
        /// <param name="objTabItemExtHeader"></param>

        public void removeItemToTabControl(string objTabItemExtHeader)
        {
            try
            {
                int i = 0;
                foreach (TabItemExt tabItem in MainTab.Items)
                {
                    if (tabItem.Header.ToString().ToLower().Equals(objTabItemExtHeader))
                    {
                        break;
                    }
                    i++;
                }

                if (i <= (MainTab.Items.Count - 1))
                {
                    MainTab.Items.RemoveAt(i);
                }

              
            }
            catch (Exception ex)
            {
                ResultResponceDialog.ShowErrorMessage(ex);
            }
        }

        public void GrayOutDisabledFields(Boolean flag, params object[] sender) /*List<object> sender)*/
        {
            System.Windows.Media.SolidColorBrush brush = System.Windows.Media.Brushes.Gray;
            if (flag)
            {
                brush = System.Windows.Media.Brushes.White;
            }
            foreach (object item in sender)
            {
                if (item is DatePicker)
                {
                    (item as DatePicker).IsEnabled = flag;
                    (item as DatePicker).Background = brush;
                }
                else if (item is TextBox)
                {
                    (item as TextBox).IsEnabled = flag;
                    (item as TextBox).Background = brush;
                }
                else if (item is ComboBox)
                {
                    (item as ComboBox).IsEnabled = flag;
                    (item as ComboBox).Background = brush;
                }

            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Inex.Common
{
    public class ResultResponceDialog
    {
        public static void ShowSucessMessage(string message)
        {
            MessageBox.Show(message, "Inex Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static void ShowWarningMessage(string message)
        {
            MessageBox.Show(message, "Inex Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void ShowErrorMessage(Exception ex)
        {
            MessageBox.Show(ex.Message, "Inex Exception", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static MessageBoxResult ShowConfirmMessage(string msg, string confirmation)
        {
            return MessageBox.Show(msg, confirmation, MessageBoxButton.YesNo, MessageBoxImage.Question);
        }
    }
}

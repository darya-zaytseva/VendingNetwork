using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
namespace VendingNetwork.Desktop
{
    public static class NotificationManager
    {
        private static List<ToastForm> openNotifications = new List<ToastForm>();
        public static void Show(string message, ToastForm.ToastType type)
        {
            ToastForm toast = new ToastForm(message, type);
            toast.FormClosed += (s, e) => {
                openNotifications.Remove(toast);
                RearrangeNotifications();
            };
            openNotifications.Add(toast);
            toast.Show();
            RearrangeNotifications();
        }
        private static void RearrangeNotifications()
        {
            int yOffset = Screen.PrimaryScreen.WorkingArea.Height - 10;
            foreach (var toast in openNotifications)
            {
                yOffset -= toast.Height + 5;
                toast.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - toast.Width - 10, yOffset);
            }
        }
    }
}
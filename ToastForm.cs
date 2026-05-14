using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace VendingNetwork.Desktop
{
    public partial class ToastForm : Form
    {
        public enum ToastType { Critical, Warning, Info }
        public ToastForm(string message, ToastType type)
        {
            InitializeComponent();
            lblMessage.Text = message;
            switch (type)
            {
                case ToastType.Critical:
                    this.BackColor = Color.FromArgb(255, 200, 200);
                    lblIcon.Text = "❌";
                    toastTimer.Interval = 10000;
                    break;
                case ToastType.Warning:
                    this.BackColor = Color.FromArgb(255, 255, 200);
                    lblIcon.Text = "⚠";
                    toastTimer.Interval = 7000;
                    break;
                case ToastType.Info:
                    this.BackColor = Color.FromArgb(200, 255, 200);
                    lblIcon.Text = "ℹ";
                    toastTimer.Interval = 5000;
                    break;
            }
        }
        private void ToastForm_Load(object sender, EventArgs e)
        {
            int x = Screen.PrimaryScreen.WorkingArea.Width - this.Width - 10;
            int y = Screen.PrimaryScreen.WorkingArea.Height - this.Height - 10;
            this.Location = new Point(x, y);
            toastTimer.Start();
        }
        private void toastTimer_Tick(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}
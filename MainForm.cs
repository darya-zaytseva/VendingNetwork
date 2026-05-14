using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VendingNetwork.Desktop.Models;

namespace VendingNetwork.Desktop
{
    public partial class MainForm : Form
    {
        public MainForm(string userFullName, string userRole)
        {
            InitializeComponent();
            DrawLogoIcon();
            lblUserInfo.Text = $"{userFullName} | {userRole}";
            LoadUserPhoto(userFullName);
            if (userRole != "Администратор")
            {
                btnAdmin.Visible = false;
            }
            LoadControl(new DashboardControl());
        }

        // Рисуем эмодзи-иконку торгового автомата
        private void DrawLogoIcon()
        {
            try
            {
                Bitmap bmp = new Bitmap(40, 40);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(100, 255, 255, 255)))
                    {
                        g.FillEllipse(brush, 2, 2, 36, 36);
                    }

                    using (Font font = new Font("Segoe UI Emoji", 20))
                    {
                        g.DrawString("🏪", font, Brushes.White, 2, 0);
                    }
                }
                pbLogo.Image = bmp;
            }
            catch
            {
                pbLogo.BackColor = Color.FromArgb(100, 255, 255, 255);
            }
        }

        private async void LoadUserPhoto(string userFullName)
        {
            try
            {
                var users = await ApiClient.GetListAsync<UserDto>("users");
                var user = users.FirstOrDefault(u => u.FullName == userFullName);
                string photoPath = user?.PhotoPath ?? "default_user.png";

                string fullPath = System.IO.Path.Combine(Application.StartupPath, photoPath);
                if (System.IO.File.Exists(fullPath))
                {
                    pbUserPhoto.Image = Image.FromFile(fullPath);
                }
                else
                {
                    pbUserPhoto.BackColor = Color.LightGray;
                }
            }
            catch
            {
                pbUserPhoto.BackColor = Color.LightGray;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }

        private void panelHealder_Paint(object sender, PaintEventArgs e) { }
        private void MainForm_Load(object sender, EventArgs e) { }
        private void lblUserInfo_Click(object sender, EventArgs e) { }

        private void LoadControl(UserControl uc)
        {
            panelContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelContent.Controls.Add(uc);
            uc.BringToFront();
        }

        private void btnDashboard_Click_1(object sender, EventArgs e)
        {
            LoadControl(new DashboardControl());
        }

        private void btnMonitor_Click_1(object sender, EventArgs e)
        {
            LoadControl(new MonitorControl());
        }

        private void btnAdmin_Click_1(object sender, EventArgs e)
        {
            LoadControl(new AdminControl());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            LoadControl(new ReportsControl());
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            LoadControl(new InventoryControl());
        }
    }
}
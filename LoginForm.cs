using System;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
namespace VendingNetwork.Desktop
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var loginData = new { Email = email, Password = password };
                var result = await ApiClient.PostAsync<JObject>("auth/login", loginData);
                string token = result["token"]?.ToString();
                string fullName = result["fullName"]?.ToString();
                int roleId = result["roleId"]?.Value<int>() ?? 2;
                ApiClient.SetToken(token);
                string userRole = roleId == 1 ? "Администратор" : "Пользователь";
                MessageBox.Show($"Успешный вход!\nДобро пожаловать, {fullName}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                MainForm mainForm = new MainForm(fullName, userRole);
                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка входа: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}
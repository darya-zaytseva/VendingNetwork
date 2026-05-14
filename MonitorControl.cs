using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VendingNetwork.Desktop.Models;
namespace VendingNetwork.Desktop
{
    public partial class MonitorControl : UserControl
    {
        private string filterStatus = "";
        private string filterConnection = "";
        private string filterExtra = "";
        private List<VendingMachineDto> allMachines = new List<VendingMachineDto>();
        private List<MaintenanceDto> allMaintenances = new List<MaintenanceDto>();
        public MonitorControl()
        {
            InitializeComponent();
            SetupGrid();
            LoadConnectionTypes();
            RefreshData();
        }
        private void SetupGrid()
        {
            dgvMachines.AutoGenerateColumns = false;
            dgvMachines.AllowUserToAddRows = false;
            dgvMachines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMachines.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dgvMachines.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            dgvMachines.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMachines.EnableHeadersVisualStyles = false;
            dgvMachines.Columns.Clear();
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Id", Name = "id", HeaderText = "№", Width = 50 });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "ConnectionType", Name = "connection_type", HeaderText = "ТП", Width = 80 });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "CashAmount", Name = "cash_amount", HeaderText = "Денежные средства", Width = 100 });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Events", Name = "events", HeaderText = "События", Width = 120 });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "ModelName", Name = "model_name", HeaderText = "Оборудование", Width = 100 });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Info", Name = "info", HeaderText = "Информация", Width = 180 });
            dgvMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Extra", Name = "extra", HeaderText = "Доп.", Width = 130 });
        }
        private void LoadConnectionTypes()
        {
            cmbFilterConnection.Items.Clear();
            cmbFilterConnection.Items.Add("Все типы");
            cmbFilterConnection.Items.Add("Ethernet");
            cmbFilterConnection.Items.Add("Wi-Fi");
            cmbFilterConnection.Items.Add("4G");
            cmbFilterConnection.SelectedIndex = 0;
            cmbFilterExtra.Items.Clear();
            cmbFilterExtra.Items.Add("Все");
            cmbFilterExtra.Items.Add("Требует внимания");
            cmbFilterExtra.Items.Add("Перегрев");
            cmbFilterExtra.Items.Add("Низкий запас");
            cmbFilterExtra.SelectedIndex = 0;
        }
        public async void RefreshData()
        {
            try
            {
                await ApiClient.PostAsync<object>("vendingmachines/emulate", new { });
                allMachines = await ApiClient.GetListAsync<VendingMachineDto>("vendingmachines");
                allMaintenances = await ApiClient.GetListAsync<MaintenanceDto>("maintenances");
                var filtered = allMachines.Where(m =>
                {
                    bool statusOk = string.IsNullOrEmpty(filterStatus) || m.Status == filterStatus;
                    bool connOk = filterConnection == "Все типы" || filterConnection == "" || m.ConnectionType == filterConnection;
                    bool extraOk = filterExtra == "Все" || filterExtra == "" || m.ExtraStatus == filterExtra;
                    return statusOk && connOk && extraOk;
                }).ToList();
                filtered = filtered.OrderBy(m => m.Status == "Работает" ? 0 : 1).ToList();
                lblTotalMachines.Text = "Итого автоматов: " + filtered.Count;
                lblTotalCash.Text = "Денег в автоматах: " + filtered.Sum(m => m.CashAmount).ToString("N2") + " ₽";
                DataTable dt = new DataTable();
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("ConnectionType", typeof(string));
                dt.Columns.Add("CashAmount", typeof(decimal));
                dt.Columns.Add("Events", typeof(string));
                dt.Columns.Add("ModelName", typeof(string));
                dt.Columns.Add("Info", typeof(string));
                dt.Columns.Add("Extra", typeof(string));
                foreach (var m in filtered)
                {
                    var lastMaint = allMaintenances
                        .Where(x => x.MachineId == m.Id)
                        .OrderByDescending(x => x.MaintenanceDate)
                        .FirstOrDefault();
                    string connectionType = !string.IsNullOrEmpty(m.ConnectionType) ? m.ConnectionType : "Ethernet";
                    string events = lastMaint?.Description ?? "Нет событий";
                    string info = $"{m.LocationAddress} | {m.Status}";
                    string extra = $"Связь: {m.SignalLevel}%, Загрузка: {m.LoadPercent}%";

                    dt.Rows.Add(m.Id, connectionType, m.CashAmount, events, m.ModelName, info, extra);
                }
                if (dt.Rows.Count == 0)
                {
                    lblNoResults.Visible = true;
                    dgvMachines.Visible = false;
                }
                else
                {
                    lblNoResults.Visible = false;
                    dgvMachines.Visible = true;
                    dgvMachines.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке: " + ex.Message);
            }
        }
        private void btnApply_Click(object sender, EventArgs e)
        {
            RefreshData();
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            filterStatus = "";
            filterConnection = "";
            filterExtra = "";
            rbAll.Checked = true;
            cmbFilterConnection.SelectedIndex = 0;
            cmbFilterExtra.SelectedIndex = 0;
            RefreshData();
        }
        private void rbStatus_CheckedChanged(object sender, EventArgs e)
        {
            if (rbWorking.Checked) filterStatus = "Работает";
            else if (rbNotWorking.Checked) filterStatus = "Не работает";
            else if (rbService.Checked) filterStatus = "В ремонте/на обслуживании";
            else filterStatus = "";
        }
        private void cmbFilterConnection_SelectedIndexChanged(object sender, EventArgs e)
        {
            filterConnection = cmbFilterConnection.Text;
        }
        private void cmbFilterExtra_SelectedIndexChanged(object sender, EventArgs e)
        {
            filterExtra = cmbFilterExtra.Text;
        }
        private void MonitorControl_Load(object sender, EventArgs e) { }
        private void dgvMachines_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
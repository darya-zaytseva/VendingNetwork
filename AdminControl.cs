using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VendingNetwork.Desktop.Models;

namespace VendingNetwork.Desktop
{
    public partial class AdminControl : UserControl
    {
        private int selectedId = 0;
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalRecords = 0;
        private List<VendingMachineDto> allMachines = new List<VendingMachineDto>();

        public AdminControl()
        {
            InitializeComponent();
            SetupGrid();
            LoadFranchiseeFilter();
            LoadFranchiseeTree();
            RefreshData();
        }

        private void SetupGrid()
        {
            dgvAdminMachines.AutoGenerateColumns = false;
            dgvAdminMachines.AllowUserToAddRows = false;
            dgvAdminMachines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdminMachines.MultiSelect = false;
            dgvAdminMachines.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            dgvAdminMachines.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAdminMachines.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            dgvAdminMachines.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAdminMachines.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvAdminMachines.EnableHeadersVisualStyles = false;
            dgvAdminMachines.Columns.Clear();
            dgvAdminMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Id", Name = "id", HeaderText = "ID", Visible = false });
            dgvAdminMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Name", Name = "name", HeaderText = "Название", Width = 110 });
            dgvAdminMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "SerialNumber", Name = "serial_number", HeaderText = "Серийный №", Visible = false });
            dgvAdminMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "ModelName", Name = "model_name", HeaderText = "Модель", Width = 90 });
            dgvAdminMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "FranchiseeName", Name = "franchisee_name", HeaderText = "Компания", Width = 120 });
            dgvAdminMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "ModemInfo", Name = "modem_info", HeaderText = "Модем", Width = 100 });
            dgvAdminMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "LocationAddress", Name = "location_address", HeaderText = "Адрес/Место", Width = 140 });
            dgvAdminMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "InstallationDate", Name = "installation_date", HeaderText = "В работе с", Width = 85 });
            dgvAdminMachines.Columns.Add(new DataGridViewTextBoxColumn
            { DataPropertyName = "Status", Name = "status", HeaderText = "Статус", Width = 100 });
            dgvAdminMachines.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "btnEditRow",
                HeaderText = "",
                Text = "✏️",
                UseColumnTextForButtonValue = true,
                Width = 30,
                FlatStyle = FlatStyle.Flat
            });
            dgvAdminMachines.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "btnDeleteRow",
                HeaderText = "",
                Text = "🗑️",
                UseColumnTextForButtonValue = true,
                Width = 30,
                FlatStyle = FlatStyle.Flat
            });
            dgvAdminMachines.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "btnDetachRow",
                HeaderText = "",
                Text = "📡❌",
                UseColumnTextForButtonValue = true,
                Width = 45,
                FlatStyle = FlatStyle.Flat
            });
        }

        private async void LoadFranchiseeFilter()
        {
            try
            {
                var franchisees = await ApiClient.GetListAsync<FranchiseeDto>("franchisees");
                var dt = new DataTable();
                dt.Columns.Add("id", typeof(int));
                dt.Columns.Add("name", typeof(string));
                dt.Rows.Add(0, "Все компании");
                foreach (var f in franchisees)
                {
                    dt.Rows.Add(f.Id, f.Name);
                }
                cmbFilterFranchisee.DisplayMember = "name";
                cmbFilterFranchisee.ValueMember = "id";
                cmbFilterFranchisee.DataSource = dt;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки фильтра: " + ex.Message);
            }
        }
        private async void LoadFranchiseeTree()
        {
            try
            {
                var franchisees = await ApiClient.GetListAsync<FranchiseeDto>("franchisees");
                tvFranchisees.Nodes.Clear();

                TreeNode root = new TreeNode("Все компании");
                root.Tag = 0;
                tvFranchisees.Nodes.Add(root);

                foreach (var f in franchisees)
                {
                    TreeNode node = new TreeNode(f.Name);
                    node.Tag = f.Id;
                    root.Nodes.Add(node);
                }

                root.Expand();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка загрузки дерева: " + ex.Message);
            }
        }

        private void tvFranchisees_AfterSelect(object sender, TreeViewEventArgs e)
        {
            int franchiseeId = (int)e.Node.Tag;
            if (franchiseeId == 0)
            {
                cmbFilterFranchisee.SelectedIndex = 0;
            }
            else
            {
                cmbFilterFranchisee.SelectedValue = franchiseeId;
            }
            currentPage = 1;
            RefreshData();
        }

        private async void RefreshData()
        {
            try
            {
                allMachines = await ApiClient.GetListAsync<VendingMachineDto>("vendingmachines");
                var filtered = allMachines.Where(m =>
                {
                    bool statusOk = cmbFilterStatus.SelectedIndex <= 0 || m.Status == cmbFilterStatus.Text;
                    bool addrOk = string.IsNullOrWhiteSpace(txtFilterAddress.Text)
                        || m.LocationAddress?.Contains(txtFilterAddress.Text) == true;
                    bool frOk = cmbFilterFranchisee.SelectedIndex <= 0
                        || m.FranchiseeId == (int)cmbFilterFranchisee.SelectedValue;
                    return statusOk && addrOk && frOk;
                }).ToList();
                totalRecords = filtered.Count;
                var pageData = filtered.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();
                DataTable dt = new DataTable();
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("SerialNumber", typeof(string));
                dt.Columns.Add("LocationAddress", typeof(string));
                dt.Columns.Add("ModelName", typeof(string));
                dt.Columns.Add("Status", typeof(string));
                dt.Columns.Add("InstallationDate", typeof(DateTime));
                dt.Columns.Add("FranchiseeName", typeof(string));
                dt.Columns.Add("ModemInfo", typeof(string));
                dt.Columns.Add("ModemId", typeof(int));
                foreach (var m in pageData)
                {
                    dt.Rows.Add(m.Id, m.Name, m.SerialNumber, m.LocationAddress,
                        m.ModelName, m.Status, m.InstallationDate,
                        m.FranchiseeId.HasValue ? "Компания " + m.FranchiseeId : "Не назначена",
                        m.ModemId.HasValue ? "Есть" : "Нет",
                        m.ModemId ?? 0);
                }
                dgvAdminMachines.DataSource = dt;
                lblRecordCount.Text = $"Показано: {pageData.Count} из {totalRecords}";
                int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                if (totalPages < 1) totalPages = 1;
                lblPageInfo.Text = $"Стр. {currentPage} из {totalPages}";
                btnPrevPage.Enabled = currentPage > 1;
                btnNextPage.Enabled = currentPage < totalPages;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка API: " + ex.Message);
            }
        }

        private void dgvAdminMachines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvAdminMachines.Columns[e.ColumnIndex].Name == "btnEditRow")
            {
                LoadRowToInputs(e.RowIndex);
                return;
            }
            if (dgvAdminMachines.Columns[e.ColumnIndex].Name == "btnDeleteRow")
            {
                int id = Convert.ToInt32(dgvAdminMachines.Rows[e.RowIndex].Cells["id"].Value);
                DeleteMachine(id);
                return;
            }
            if (dgvAdminMachines.Columns[e.ColumnIndex].Name == "btnDetachRow")
            {
                int id = Convert.ToInt32(dgvAdminMachines.Rows[e.RowIndex].Cells["id"].Value);
                DetachModem(id);
                return;
            }
            LoadRowToInputs(e.RowIndex);
        }

        private void LoadRowToInputs(int rowIndex)
        {
            DataGridViewRow row = dgvAdminMachines.Rows[rowIndex];
            selectedId = Convert.ToInt32(row.Cells["id"].Value);
            txtName.Text = row.Cells["name"].Value?.ToString() ?? "";
            txtSerial.Text = row.Cells["serial_number"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["location_address"].Value?.ToString() ?? "";
            txtModel.Text = row.Cells["model_name"].Value?.ToString() ?? "";
            cmbStatus.Text = row.Cells["status"].Value?.ToString() ?? "";
        }
        private async void DeleteMachine(int id)
        {
            var result = MessageBox.Show("Удалить этот автомат?", "Внимание",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    await ApiClient.DeleteAsync($"vendingmachines/{id}");
                    NotificationManager.Show("Автомат удален из системы!", ToastForm.ToastType.Info);
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }
        private async void DetachModem(int machineId)
        {
            var machine = allMachines.FirstOrDefault(m => m.Id == machineId);
            if (machine?.ModemId == null)
            {
                NotificationManager.Show("У автомата нет привязанного модема!", ToastForm.ToastType.Warning);
                return;
            }
            var result = MessageBox.Show(
                "Отвязать модем от этого автомата?\n\nАвтомат останется в списке, поле модема станет пустым.",
                "Подтверждение отвязки", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var updateData = new
                    {
                        Name = machine.Name,
                        SerialNumber = machine.SerialNumber,
                        LocationAddress = machine.LocationAddress,
                        ModelName = machine.ModelName,
                        Status = machine.Status,
                        FranchiseeId = machine.FranchiseeId,
                        ModemId = -1,
                        Country = machine.Country,
                        ResourceHours = machine.ResourceHours
                    };
                    await ApiClient.PutAsync($"vendingmachines/{machineId}", updateData);
                    NotificationManager.Show("Модем успешно отвязан!", ToastForm.ToastType.Info);
                    RefreshData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSerial.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                NotificationManager.Show("Заполните обязательные поля!", ToastForm.ToastType.Warning);
                return;
            }
            if (txtSerial.Text.Length < 5)
            {
                MessageBox.Show("Серийный номер слишком короткий!");
                return;
            }
            try
            {
                var newMachine = new
                {
                    Name = txtName.Text,
                    SerialNumber = txtSerial.Text,
                    InventoryNumber = "",
                    LocationAddress = txtAddress.Text,
                    ModelName = txtModel.Text,
                    Status = cmbStatus.Text ?? "Работает",
                    FranchiseeId = (int?)null,
                    ModemId = (int?)null,
                    Country = "Россия",
                    ResourceHours = 0
                };
                await ApiClient.PostAsync<object>("vendingmachines", newMachine);
                NotificationManager.Show("Автомат успешно добавлен!", ToastForm.ToastType.Info);
                RefreshData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Сначала выберите строку в таблице!");
                return;
            }
            try
            {
                var machine = allMachines.FirstOrDefault(m => m.Id == selectedId);
                var updateData = new
                {
                    Name = txtName.Text,
                    SerialNumber = txtSerial.Text,
                    InventoryNumber = machine?.InventoryNumber ?? "",
                    LocationAddress = txtAddress.Text,
                    ModelName = txtModel.Text,
                    Status = cmbStatus.Text,
                    FranchiseeId = machine?.FranchiseeId,
                    ModemId = machine?.ModemId,
                    Country = machine?.Country ?? "Россия",
                    ResourceHours = machine?.ResourceHours ?? 0
                };
                await ApiClient.PutAsync($"vendingmachines/{selectedId}", updateData);
                NotificationManager.Show("Данные обновлены!", ToastForm.ToastType.Info);
                RefreshData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtName.Clear(); txtSerial.Clear(); txtAddress.Clear(); txtModel.Clear();
            cmbStatus.SelectedIndex = -1; selectedId = 0;
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            RefreshData();
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            txtFilterAddress.Clear();
            cmbFilterStatus.SelectedIndex = 0;
            cmbFilterFranchisee.SelectedIndex = 0;
            currentPage = 1;
            RefreshData();
        }

        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 1) { currentPage--; RefreshData(); }
        }

        private void btnNextPage_Click(object sender, EventArgs e)
        {
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (currentPage < totalPages) { currentPage++; RefreshData(); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;
            DeleteMachine(selectedId);
        }
        private void btnImportUsers_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
                openFileDialog.Title = "Выберите файл с пользователями";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                    ExcelImporter.ImportUsers(openFileDialog.FileName);
            }
        }
        private void btnImportMachines_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel|*.xlsx", Title = "Выберите автоматы" })
            {
                if (ofd.ShowDialog() == DialogResult.OK) ExcelImporter.ImportMachines(ofd.FileName);
            }
        }
        private void btnImportProducts_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel|*.xlsx", Title = "Выберите товары" })
            {
                if (ofd.ShowDialog() == DialogResult.OK) ExcelImporter.ImportProducts(ofd.FileName);
            }
        }
        private void btnImportSales_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel|*.xlsx", Title = "Выберите продажи" })
            {
                if (ofd.ShowDialog() == DialogResult.OK) ExcelImporter.ImportSales(ofd.FileName);
            }
        }
        private void AdminControl_Load(object sender, EventArgs e) { }
    }
}
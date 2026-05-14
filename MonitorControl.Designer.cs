namespace VendingNetwork.Desktop
{
    partial class MonitorControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelFilters = new System.Windows.Forms.Panel();
            this.groupBoxStatus = new System.Windows.Forms.GroupBox();
            this.rbAll = new System.Windows.Forms.RadioButton();
            this.rbService = new System.Windows.Forms.RadioButton();
            this.rbNotWorking = new System.Windows.Forms.RadioButton();
            this.rbWorking = new System.Windows.Forms.RadioButton();
            this.cmbFilterExtra = new System.Windows.Forms.ComboBox();
            this.labelExtra = new System.Windows.Forms.Label();
            this.cmbFilterConnection = new System.Windows.Forms.ComboBox();
            this.labelConnection = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.panelInfo = new System.Windows.Forms.Panel();
            this.lblTotalCash = new System.Windows.Forms.Label();
            this.lblTotalMachines = new System.Windows.Forms.Label();
            this.dgvMachines = new System.Windows.Forms.DataGridView();
            this.lblNoResults = new System.Windows.Forms.Label();
            this.panelFilters.SuspendLayout();
            this.groupBoxStatus.SuspendLayout();
            this.panelInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).BeginInit();
            this.SuspendLayout();
            // 
            // panelFilters
            // 
            this.panelFilters.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panelFilters.Controls.Add(this.groupBoxStatus);
            this.panelFilters.Controls.Add(this.cmbFilterExtra);
            this.panelFilters.Controls.Add(this.labelExtra);
            this.panelFilters.Controls.Add(this.cmbFilterConnection);
            this.panelFilters.Controls.Add(this.labelConnection);
            this.panelFilters.Controls.Add(this.btnReset);
            this.panelFilters.Controls.Add(this.btnApply);
            this.panelFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilters.Location = new System.Drawing.Point(0, 0);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new System.Drawing.Size(800, 100);
            this.panelFilters.TabIndex = 0;
            // 
            // groupBoxStatus
            // 
            this.groupBoxStatus.Controls.Add(this.rbAll);
            this.groupBoxStatus.Controls.Add(this.rbService);
            this.groupBoxStatus.Controls.Add(this.rbNotWorking);
            this.groupBoxStatus.Controls.Add(this.rbWorking);
            this.groupBoxStatus.Location = new System.Drawing.Point(10, 5);
            this.groupBoxStatus.Name = "groupBoxStatus";
            this.groupBoxStatus.Size = new System.Drawing.Size(320, 45);
            this.groupBoxStatus.TabIndex = 0;
            this.groupBoxStatus.TabStop = false;
            this.groupBoxStatus.Text = "Общее состояние";
            // 
            // rbAll
            // 
            this.rbAll.AutoSize = true;
            this.rbAll.Checked = true;
            this.rbAll.Location = new System.Drawing.Point(260, 18);
            this.rbAll.Name = "rbAll";
            this.rbAll.Size = new System.Drawing.Size(44, 17);
            this.rbAll.TabIndex = 3;
            this.rbAll.TabStop = true;
            this.rbAll.Text = "Все";
            this.rbAll.UseVisualStyleBackColor = true;
            this.rbAll.CheckedChanged += new System.EventHandler(this.rbStatus_CheckedChanged);
            // 
            // rbService
            // 
            this.rbService.AutoSize = true;
            this.rbService.ForeColor = System.Drawing.Color.Blue;
            this.rbService.Location = new System.Drawing.Point(170, 18);
            this.rbService.Name = "rbService";
            this.rbService.Size = new System.Drawing.Size(84, 17);
            this.rbService.TabIndex = 2;
            this.rbService.Text = "Обслуживание";
            this.rbService.UseVisualStyleBackColor = true;
            this.rbService.CheckedChanged += new System.EventHandler(this.rbStatus_CheckedChanged);
            // 
            // rbNotWorking
            // 
            this.rbNotWorking.AutoSize = true;
            this.rbNotWorking.ForeColor = System.Drawing.Color.Red;
            this.rbNotWorking.Location = new System.Drawing.Point(80, 18);
            this.rbNotWorking.Name = "rbNotWorking";
            this.rbNotWorking.Size = new System.Drawing.Size(84, 17);
            this.rbNotWorking.TabIndex = 1;
            this.rbNotWorking.Text = "Не работает";
            this.rbNotWorking.UseVisualStyleBackColor = true;
            this.rbNotWorking.CheckedChanged += new System.EventHandler(this.rbStatus_CheckedChanged);
            // 
            // rbWorking
            // 
            this.rbWorking.AutoSize = true;
            this.rbWorking.ForeColor = System.Drawing.Color.Green;
            this.rbWorking.Location = new System.Drawing.Point(6, 18);
            this.rbWorking.Name = "rbWorking";
            this.rbWorking.Size = new System.Drawing.Size(68, 17);
            this.rbWorking.TabIndex = 0;
            this.rbWorking.Text = "Работает";
            this.rbWorking.UseVisualStyleBackColor = true;
            this.rbWorking.CheckedChanged += new System.EventHandler(this.rbStatus_CheckedChanged);
            // 
            // cmbFilterExtra
            // 
            this.cmbFilterExtra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterExtra.FormattingEnabled = true;
            this.cmbFilterExtra.Location = new System.Drawing.Point(500, 55);
            this.cmbFilterExtra.Name = "cmbFilterExtra";
            this.cmbFilterExtra.Size = new System.Drawing.Size(130, 21);
            this.cmbFilterExtra.TabIndex = 5;
            this.cmbFilterExtra.SelectedIndexChanged += new System.EventHandler(this.cmbFilterExtra_SelectedIndexChanged);
            // 
            // labelExtra
            // 
            this.labelExtra.AutoSize = true;
            this.labelExtra.Location = new System.Drawing.Point(420, 58);
            this.labelExtra.Name = "labelExtra";
            this.labelExtra.Size = new System.Drawing.Size(75, 13);
            this.labelExtra.TabIndex = 4;
            this.labelExtra.Text = "Доп. статусы:";
            // 
            // cmbFilterConnection
            // 
            this.cmbFilterConnection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterConnection.FormattingEnabled = true;
            this.cmbFilterConnection.Location = new System.Drawing.Point(500, 20);
            this.cmbFilterConnection.Name = "cmbFilterConnection";
            this.cmbFilterConnection.Size = new System.Drawing.Size(130, 21);
            this.cmbFilterConnection.TabIndex = 3;
            this.cmbFilterConnection.SelectedIndexChanged += new System.EventHandler(this.cmbFilterConnection_SelectedIndexChanged);
            // 
            // labelConnection
            // 
            this.labelConnection.AutoSize = true;
            this.labelConnection.Location = new System.Drawing.Point(420, 23);
            this.labelConnection.Name = "labelConnection";
            this.labelConnection.Size = new System.Drawing.Size(78, 13);
            this.labelConnection.TabIndex = 2;
            this.labelConnection.Text = "Тип подключения:";
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.LightYellow;
            this.btnReset.Location = new System.Drawing.Point(710, 55);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "Сбросить";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.LightGreen;
            this.btnApply.Location = new System.Drawing.Point(710, 18);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(75, 23);
            this.btnApply.TabIndex = 6;
            this.btnApply.Text = "Применить";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // panelInfo
            // 
            this.panelInfo.BackColor = System.Drawing.Color.Lavender;
            this.panelInfo.Controls.Add(this.lblTotalCash);
            this.panelInfo.Controls.Add(this.lblTotalMachines);
            this.panelInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInfo.Location = new System.Drawing.Point(0, 100);
            this.panelInfo.Name = "panelInfo";
            this.panelInfo.Size = new System.Drawing.Size(800, 35);
            this.panelInfo.TabIndex = 1;
            // 
            // lblTotalCash
            // 
            this.lblTotalCash.AutoSize = true;
            this.lblTotalCash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalCash.Location = new System.Drawing.Point(400, 10);
            this.lblTotalCash.Name = "lblTotalCash";
            this.lblTotalCash.Size = new System.Drawing.Size(160, 15);
            this.lblTotalCash.TabIndex = 1;
            this.lblTotalCash.Text = "Денег в автоматах: 0 ₽";
            // 
            // lblTotalMachines
            // 
            this.lblTotalMachines.AutoSize = true;
            this.lblTotalMachines.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTotalMachines.Location = new System.Drawing.Point(10, 10);
            this.lblTotalMachines.Name = "lblTotalMachines";
            this.lblTotalMachines.Size = new System.Drawing.Size(140, 15);
            this.lblTotalMachines.TabIndex = 0;
            this.lblTotalMachines.Text = "Итого автоматов: 0";
            // 
            // dgvMachines
            // 
            this.dgvMachines.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvMachines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMachines.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dgvMachines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMachines.Location = new System.Drawing.Point(0, 135);
            this.dgvMachines.Name = "dgvMachines";
            this.dgvMachines.Size = new System.Drawing.Size(800, 315);
            this.dgvMachines.TabIndex = 2;
            this.dgvMachines.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMachines_CellContentClick);
            // 
            // lblNoResults
            // 
            this.lblNoResults.AutoSize = true;
            this.lblNoResults.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblNoResults.ForeColor = System.Drawing.Color.Gray;
            this.lblNoResults.Location = new System.Drawing.Point(200, 250);
            this.lblNoResults.Name = "lblNoResults";
            this.lblNoResults.Size = new System.Drawing.Size(400, 20);
            this.lblNoResults.TabIndex = 3;
            this.lblNoResults.Text = "По заданным фильтрам ничего не найдено";
            this.lblNoResults.Visible = false;
            // 
            // MonitorControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.Controls.Add(this.lblNoResults);
            this.Controls.Add(this.dgvMachines);
            this.Controls.Add(this.panelInfo);
            this.Controls.Add(this.panelFilters);
            this.Name = "MonitorControl";
            this.Size = new System.Drawing.Size(800, 450);
            this.Load += new System.EventHandler(this.MonitorControl_Load);
            this.panelFilters.ResumeLayout(false);
            this.panelFilters.PerformLayout();
            this.groupBoxStatus.ResumeLayout(false);
            this.groupBoxStatus.PerformLayout();
            this.panelInfo.ResumeLayout(false);
            this.panelInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMachines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.GroupBox groupBoxStatus;
        private System.Windows.Forms.RadioButton rbAll;
        private System.Windows.Forms.RadioButton rbService;
        private System.Windows.Forms.RadioButton rbNotWorking;
        private System.Windows.Forms.RadioButton rbWorking;
        private System.Windows.Forms.ComboBox cmbFilterExtra;
        private System.Windows.Forms.Label labelExtra;
        private System.Windows.Forms.ComboBox cmbFilterConnection;
        private System.Windows.Forms.Label labelConnection;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Panel panelInfo;
        private System.Windows.Forms.Label lblTotalCash;
        private System.Windows.Forms.Label lblTotalMachines;
        private System.Windows.Forms.DataGridView dgvMachines;
        private System.Windows.Forms.Label lblNoResults;
    }
}
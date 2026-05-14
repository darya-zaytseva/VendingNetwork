namespace VendingNetwork.Desktop
{
    partial class AdminControl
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
            this.dgvAdminMachines = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSerial = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnImportUsers = new System.Windows.Forms.Button();
            this.btnImportMachines = new System.Windows.Forms.Button();
            this.btnImportProducts = new System.Windows.Forms.Button();
            this.btnImportSales = new System.Windows.Forms.Button();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.txtFilterAddress = new System.Windows.Forms.TextBox();
            this.cmbFilterFranchisee = new System.Windows.Forms.ComboBox();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.lblRecordCount = new System.Windows.Forms.Label();
            this.btnPrevPage = new System.Windows.Forms.Button();
            this.btnNextPage = new System.Windows.Forms.Button();
            this.lblPageInfo = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.tvFranchisees = new System.Windows.Forms.TreeView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminMachines)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAdminMachines
            // 
            this.dgvAdminMachines.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dgvAdminMachines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdminMachines.Location = new System.Drawing.Point(0, 0);
            this.dgvAdminMachines.Name = "dgvAdminMachines";
            this.dgvAdminMachines.Size = new System.Drawing.Size(1000, 280);
            this.dgvAdminMachines.TabIndex = 0;
            this.dgvAdminMachines.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAdminMachines_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 369);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Серийный №";
            // 
            // txtSerial
            // 
            this.txtSerial.Location = new System.Drawing.Point(81, 366);
            this.txtSerial.Name = "txtSerial";
            this.txtSerial.Size = new System.Drawing.Size(150, 20);
            this.txtSerial.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 395);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Адрес";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(81, 392);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(300, 20);
            this.txtAddress.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 421);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Модель";
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(81, 418);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(150, 20);
            this.txtModel.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 447);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Статус";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Работает",
            "Не работает",
            "На обслуживании",
            "В ремонте"});
            this.cmbStatus.Location = new System.Drawing.Point(81, 444);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(121, 21);
            this.cmbStatus.TabIndex = 8;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnAdd.Location = new System.Drawing.Point(81, 471);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(75, 23);
            this.btnAdd.TabIndex = 9;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnEdit.Location = new System.Drawing.Point(162, 471);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(75, 23);
            this.btnEdit.TabIndex = 10;
            this.btnEdit.Text = "Изменить";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnDelete.Location = new System.Drawing.Point(243, 471);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 23);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnImportUsers
            // 
            this.btnImportUsers.BackColor = System.Drawing.Color.IndianRed;
            this.btnImportUsers.Location = new System.Drawing.Point(81, 500);
            this.btnImportUsers.Name = "btnImportUsers";
            this.btnImportUsers.Size = new System.Drawing.Size(156, 23);
            this.btnImportUsers.TabIndex = 12;
            this.btnImportUsers.Text = "Импорт пользователей";
            this.btnImportUsers.UseVisualStyleBackColor = false;
            this.btnImportUsers.Click += new System.EventHandler(this.btnImportUsers_Click);
            // 
            // btnImportMachines
            // 
            this.btnImportMachines.BackColor = System.Drawing.Color.LightCoral;
            this.btnImportMachines.Location = new System.Drawing.Point(81, 529);
            this.btnImportMachines.Name = "btnImportMachines";
            this.btnImportMachines.Size = new System.Drawing.Size(156, 23);
            this.btnImportMachines.TabIndex = 13;
            this.btnImportMachines.Text = "Импорт автоматов";
            this.btnImportMachines.UseVisualStyleBackColor = false;
            this.btnImportMachines.Click += new System.EventHandler(this.btnImportMachines_Click);
            // 
            // btnImportProducts
            // 
            this.btnImportProducts.BackColor = System.Drawing.Color.Salmon;
            this.btnImportProducts.Location = new System.Drawing.Point(81, 558);
            this.btnImportProducts.Name = "btnImportProducts";
            this.btnImportProducts.Size = new System.Drawing.Size(156, 23);
            this.btnImportProducts.TabIndex = 14;
            this.btnImportProducts.Text = "Импорт товаров";
            this.btnImportProducts.UseVisualStyleBackColor = false;
            this.btnImportProducts.Click += new System.EventHandler(this.btnImportProducts_Click);
            // 
            // btnImportSales
            // 
            this.btnImportSales.BackColor = System.Drawing.Color.LightSalmon;
            this.btnImportSales.Location = new System.Drawing.Point(81, 587);
            this.btnImportSales.Name = "btnImportSales";
            this.btnImportSales.Size = new System.Drawing.Size(156, 23);
            this.btnImportSales.TabIndex = 15;
            this.btnImportSales.Text = "Импорт продаж";
            this.btnImportSales.UseVisualStyleBackColor = false;
            this.btnImportSales.Click += new System.EventHandler(this.btnImportSales_Click);
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.FormattingEnabled = true;
            this.cmbFilterStatus.Items.AddRange(new object[] {
            "Все статусы",
            "Работает",
            "Не работает",
            "На обслуживании",
            "В ремонте"});
            this.cmbFilterStatus.Location = new System.Drawing.Point(3, 286);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(130, 21);
            this.cmbFilterStatus.TabIndex = 16;
            // 
            // txtFilterAddress
            // 
            this.txtFilterAddress.Location = new System.Drawing.Point(139, 286);
            this.txtFilterAddress.Name = "txtFilterAddress";
            this.txtFilterAddress.Size = new System.Drawing.Size(150, 20);
            this.txtFilterAddress.TabIndex = 17;
            // 
            // cmbFilterFranchisee
            // 
            this.cmbFilterFranchisee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterFranchisee.FormattingEnabled = true;
            this.cmbFilterFranchisee.Location = new System.Drawing.Point(295, 286);
            this.cmbFilterFranchisee.Name = "cmbFilterFranchisee";
            this.cmbFilterFranchisee.Size = new System.Drawing.Size(130, 21);
            this.cmbFilterFranchisee.TabIndex = 18;
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.BackColor = System.Drawing.Color.LightGreen;
            this.btnApplyFilter.Location = new System.Drawing.Point(431, 284);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(75, 23);
            this.btnApplyFilter.TabIndex = 19;
            this.btnApplyFilter.Text = "Применить";
            this.btnApplyFilter.UseVisualStyleBackColor = false;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.BackColor = System.Drawing.Color.LightYellow;
            this.btnResetFilter.Location = new System.Drawing.Point(512, 284);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(75, 23);
            this.btnResetFilter.TabIndex = 20;
            this.btnResetFilter.Text = "Сбросить";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // lblRecordCount
            // 
            this.lblRecordCount.AutoSize = true;
            this.lblRecordCount.Location = new System.Drawing.Point(600, 289);
            this.lblRecordCount.Name = "lblRecordCount";
            this.lblRecordCount.Size = new System.Drawing.Size(100, 13);
            this.lblRecordCount.TabIndex = 21;
            this.lblRecordCount.Text = "Показано: 0 из 0";
            // 
            // btnPrevPage
            // 
            this.btnPrevPage.Location = new System.Drawing.Point(750, 284);
            this.btnPrevPage.Name = "btnPrevPage";
            this.btnPrevPage.Size = new System.Drawing.Size(30, 23);
            this.btnPrevPage.TabIndex = 22;
            this.btnPrevPage.Text = "<";
            this.btnPrevPage.UseVisualStyleBackColor = true;
            this.btnPrevPage.Click += new System.EventHandler(this.btnPrevPage_Click);
            // 
            // lblPageInfo
            // 
            this.lblPageInfo.AutoSize = true;
            this.lblPageInfo.Location = new System.Drawing.Point(785, 289);
            this.lblPageInfo.Name = "lblPageInfo";
            this.lblPageInfo.Size = new System.Drawing.Size(50, 13);
            this.lblPageInfo.TabIndex = 23;
            this.lblPageInfo.Text = "Стр. 1 из 1";
            // 
            // btnNextPage
            // 
            this.btnNextPage.Location = new System.Drawing.Point(840, 284);
            this.btnNextPage.Name = "btnNextPage";
            this.btnNextPage.Size = new System.Drawing.Size(30, 23);
            this.btnNextPage.TabIndex = 24;
            this.btnNextPage.Text = ">";
            this.btnNextPage.UseVisualStyleBackColor = true;
            this.btnNextPage.Click += new System.EventHandler(this.btnNextPage_Click);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(300, 366);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(150, 20);
            this.txtName.TabIndex = 25;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(237, 369);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(57, 13);
            this.labelName.TabIndex = 26;
            this.labelName.Text = "Название";
            // 
            // tvFranchisees
            // 
            this.tvFranchisees.Location = new System.Drawing.Point(1005, 0);
            this.tvFranchisees.Name = "tvFranchisees";
            this.tvFranchisees.Size = new System.Drawing.Size(200, 280);
            this.tvFranchisees.TabIndex = 27;
            this.tvFranchisees.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvFranchisees_AfterSelect);
            // 
            // AdminControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.Controls.Add(this.tvFranchisees);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnNextPage);
            this.Controls.Add(this.lblPageInfo);
            this.Controls.Add(this.btnPrevPage);
            this.Controls.Add(this.lblRecordCount);
            this.Controls.Add(this.btnResetFilter);
            this.Controls.Add(this.btnApplyFilter);
            this.Controls.Add(this.cmbFilterFranchisee);
            this.Controls.Add(this.txtFilterAddress);
            this.Controls.Add(this.cmbFilterStatus);
            this.Controls.Add(this.btnImportSales);
            this.Controls.Add(this.btnImportProducts);
            this.Controls.Add(this.btnImportMachines);
            this.Controls.Add(this.btnImportUsers);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSerial);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvAdminMachines);
            this.Name = "AdminControl";
            this.Size = new System.Drawing.Size(1205, 620);
            this.Load += new System.EventHandler(this.AdminControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminMachines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgvAdminMachines;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSerial;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnImportUsers;
        private System.Windows.Forms.Button btnImportMachines;
        private System.Windows.Forms.Button btnImportProducts;
        private System.Windows.Forms.Button btnImportSales;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.TextBox txtFilterAddress;
        private System.Windows.Forms.ComboBox cmbFilterFranchisee;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.Label lblRecordCount;
        private System.Windows.Forms.Button btnPrevPage;
        private System.Windows.Forms.Button btnNextPage;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TreeView tvFranchisees;
    }
}
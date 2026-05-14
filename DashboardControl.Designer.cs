namespace VendingNetwork.Desktop
{
    partial class DashboardControl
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();

            this.panel1 = new System.Windows.Forms.Panel();
            this.chartEfficiency = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblEfficiencyValue = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblServiceToday = new System.Windows.Forms.Label();
            this.lblCollectionValue = new System.Windows.Forms.Label();
            this.labelCollection = new System.Windows.Forms.Label();
            this.lblNeedsService = new System.Windows.Forms.Label();
            this.lblSalesValue = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.chartStatus = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label6 = new System.Windows.Forms.Label();
            this.chartSales = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.rbAmount = new System.Windows.Forms.RadioButton();
            this.rbQuantity = new System.Windows.Forms.RadioButton();
            this.panelNews = new System.Windows.Forms.Panel();
            this.dgvNews = new System.Windows.Forms.DataGridView();
            this.labelNewsTitle = new System.Windows.Forms.Label();

            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEfficiency)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSales)).BeginInit();
            this.panelNews.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNews)).BeginInit();
            this.SuspendLayout();

            // panel1 — Эффективность сети
            this.panel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panel1.Controls.Add(this.chartEfficiency);
            this.panel1.Controls.Add(this.lblEfficiencyValue);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(20, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(250, 100);
            this.panel1.TabIndex = 0;

            // chartEfficiency
            chartArea1.Name = "ChartArea1";
            this.chartEfficiency.ChartAreas.Add(chartArea1);
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chartEfficiency.Legends.Add(legend1);
            this.chartEfficiency.Location = new System.Drawing.Point(150, 5);
            this.chartEfficiency.Name = "chartEfficiency";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartEfficiency.Series.Add(series1);
            this.chartEfficiency.Size = new System.Drawing.Size(90, 90);
            this.chartEfficiency.TabIndex = 2;
            this.chartEfficiency.Text = "chartEfficiency";

            // lblEfficiencyValue
            this.lblEfficiencyValue.AutoSize = true;
            this.lblEfficiencyValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblEfficiencyValue.Location = new System.Drawing.Point(10, 40);
            this.lblEfficiencyValue.Name = "lblEfficiencyValue";
            this.lblEfficiencyValue.Size = new System.Drawing.Size(45, 24);
            this.lblEfficiencyValue.TabIndex = 1;
            this.lblEfficiencyValue.Text = "0%";

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(10, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Эффективность сети";
            this.label1.Click += new System.EventHandler(this.label1_Click_1);

            // panel2 — Сводка
            this.panel2.BackColor = System.Drawing.Color.LightBlue;
            this.panel2.Controls.Add(this.lblServiceToday);
            this.panel2.Controls.Add(this.lblCollectionValue);
            this.panel2.Controls.Add(this.labelCollection);
            this.panel2.Controls.Add(this.lblNeedsService);
            this.panel2.Controls.Add(this.lblSalesValue);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(280, 20);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(250, 100);
            this.panel2.TabIndex = 2;

            // lblServiceToday
            this.lblServiceToday.AutoSize = true;
            this.lblServiceToday.Location = new System.Drawing.Point(3, 75);
            this.lblServiceToday.Name = "lblServiceToday";
            this.lblServiceToday.Size = new System.Drawing.Size(118, 13);
            this.lblServiceToday.TabIndex = 5;
            this.lblServiceToday.Text = "Обслуживание: 0 шт.";

            // lblCollectionValue
            this.lblCollectionValue.AutoSize = true;
            this.lblCollectionValue.Location = new System.Drawing.Point(90, 43);
            this.lblCollectionValue.Name = "lblCollectionValue";
            this.lblCollectionValue.Size = new System.Drawing.Size(25, 13);
            this.lblCollectionValue.TabIndex = 4;
            this.lblCollectionValue.Text = "0 ₽";

            // labelCollection
            this.labelCollection.AutoSize = true;
            this.labelCollection.Location = new System.Drawing.Point(3, 43);
            this.labelCollection.Name = "labelCollection";
            this.labelCollection.Size = new System.Drawing.Size(72, 13);
            this.labelCollection.TabIndex = 3;
            this.labelCollection.Text = "Инкассация:";

            // lblNeedsService
            this.lblNeedsService.AutoSize = true;
            this.lblNeedsService.Location = new System.Drawing.Point(3, 58);
            this.lblNeedsService.Name = "lblNeedsService";
            this.lblNeedsService.Size = new System.Drawing.Size(138, 13);
            this.lblNeedsService.TabIndex = 2;
            this.lblNeedsService.Text = "Требуют внимания: 0 шт.";

            // lblSalesValue
            this.lblSalesValue.AutoSize = true;
            this.lblSalesValue.Location = new System.Drawing.Point(90, 10);
            this.lblSalesValue.Name = "lblSalesValue";
            this.lblSalesValue.Size = new System.Drawing.Size(25, 13);
            this.lblSalesValue.TabIndex = 1;
            this.lblSalesValue.Text = "0 ₽";
            this.lblSalesValue.Click += new System.EventHandler(this.label3_Click);

            // label4
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(3, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Продажи (сегодня)";
            this.label4.Click += new System.EventHandler(this.label4_Click);

            // panel3 — Состояние сети
            this.panel3.BackColor = System.Drawing.Color.Lavender;
            this.panel3.Controls.Add(this.chartStatus);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Location = new System.Drawing.Point(540, 20);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(250, 100);
            this.panel3.TabIndex = 3;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);

            // chartStatus
            chartArea2.Name = "ChartArea1";
            this.chartStatus.ChartAreas.Add(chartArea2);
            legend2.Enabled = false;
            legend2.Name = "Legend1";
            this.chartStatus.Legends.Add(legend2);
            this.chartStatus.Location = new System.Drawing.Point(140, 5);
            this.chartStatus.Name = "chartStatus";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartStatus.Series.Add(series2);
            this.chartStatus.Size = new System.Drawing.Size(100, 90);
            this.chartStatus.TabIndex = 1;
            this.chartStatus.Text = "chartStatus";

            // label6
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(10, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 15);
            this.label6.TabIndex = 0;
            this.label6.Text = "Состояние сети";

            // chartSales — Динамика продаж
            this.chartSales.BackColor = System.Drawing.Color.DarkSlateBlue;
            chartArea3.Name = "ChartArea1";
            this.chartSales.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartSales.Legends.Add(legend3);
            this.chartSales.Location = new System.Drawing.Point(20, 130);
            this.chartSales.Name = "chartSales";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartSales.Series.Add(series3);
            this.chartSales.Size = new System.Drawing.Size(350, 250);
            this.chartSales.TabIndex = 4;
            this.chartSales.Text = "chartSales";

            // rbAmount
            this.rbAmount.AutoSize = true;
            this.rbAmount.Checked = true;
            this.rbAmount.Location = new System.Drawing.Point(20, 390);
            this.rbAmount.Name = "rbAmount";
            this.rbAmount.Size = new System.Drawing.Size(90, 17);
            this.rbAmount.TabIndex = 6;
            this.rbAmount.TabStop = true;
            this.rbAmount.Text = "По сумме (₽)";
            this.rbAmount.UseVisualStyleBackColor = true;
            this.rbAmount.CheckedChanged += new System.EventHandler(this.rbAmount_CheckedChanged);

            // rbQuantity
            this.rbQuantity.AutoSize = true;
            this.rbQuantity.Location = new System.Drawing.Point(130, 390);
            this.rbQuantity.Name = "rbQuantity";
            this.rbQuantity.Size = new System.Drawing.Size(121, 17);
            this.rbQuantity.TabIndex = 7;
            this.rbQuantity.TabStop = true;
            this.rbQuantity.Text = "По количеству (шт)";
            this.rbQuantity.UseVisualStyleBackColor = true;
            this.rbQuantity.CheckedChanged += new System.EventHandler(this.rbQuantity_CheckedChanged);

            // panelNews — Новости
            this.panelNews.BackColor = System.Drawing.Color.LavenderBlush;
            this.panelNews.Controls.Add(this.dgvNews);
            this.panelNews.Controls.Add(this.labelNewsTitle);
            this.panelNews.Location = new System.Drawing.Point(20, 420);
            this.panelNews.Name = "panelNews";
            this.panelNews.Size = new System.Drawing.Size(770, 120);
            this.panelNews.TabIndex = 8;

            // dgvNews
            this.dgvNews.AllowUserToAddRows = false;
            this.dgvNews.AllowUserToDeleteRows = false;
            this.dgvNews.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNews.BackgroundColor = System.Drawing.Color.LavenderBlush;
            this.dgvNews.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNews.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNews.Location = new System.Drawing.Point(3, 25);
            this.dgvNews.Name = "dgvNews";
            this.dgvNews.ReadOnly = true;
            this.dgvNews.RowHeadersVisible = false;
            this.dgvNews.Size = new System.Drawing.Size(764, 92);
            this.dgvNews.TabIndex = 1;

            // labelNewsTitle
            this.labelNewsTitle.AutoSize = true;
            this.labelNewsTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelNewsTitle.Location = new System.Drawing.Point(3, 5);
            this.labelNewsTitle.Name = "labelNewsTitle";
            this.labelNewsTitle.Size = new System.Drawing.Size(56, 15);
            this.labelNewsTitle.TabIndex = 0;
            this.labelNewsTitle.Text = "Новости";

            // DashboardControl
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.Controls.Add(this.panelNews);
            this.Controls.Add(this.rbQuantity);
            this.Controls.Add(this.rbAmount);
            this.Controls.Add(this.chartSales);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "DashboardControl";
            this.Size = new System.Drawing.Size(1000, 550);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEfficiency)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSales)).EndInit();
            this.panelNews.ResumeLayout(false);
            this.panelNews.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNews)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEfficiency;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblEfficiencyValue;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblSalesValue;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSales;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStatus;
        private System.Windows.Forms.Label lblNeedsService;
        private System.Windows.Forms.RadioButton rbAmount;
        private System.Windows.Forms.RadioButton rbQuantity;
        private System.Windows.Forms.Label lblCollectionValue;
        private System.Windows.Forms.Label labelCollection;
        private System.Windows.Forms.Label lblServiceToday;
        private System.Windows.Forms.Panel panelNews;
        private System.Windows.Forms.DataGridView dgvNews;
        private System.Windows.Forms.Label labelNewsTitle;
    }
}
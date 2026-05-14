using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Threading.Tasks;
using VendingNetwork.Desktop.Models;
namespace VendingNetwork.Desktop
{
    public partial class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
            LoadDashboardData();
        }
        public async void LoadDashboardData()
        {
            try
            {
                await UpdateEfficiencyChart();
                await UpdateStatusChart();
                await UpdateSummaryLabels();
                await UpdateSalesChart();
                await LoadNews();
                NotificationManager.Show("Успешно: Данные сети обновлены!", ToastForm.ToastType.Info);
                NotificationManager.Show("Внимание: 2 автомата требуют обслуживания", ToastForm.ToastType.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }
        private async Task UpdateEfficiencyChart()
        {
            chartEfficiency.Series.Clear();
            Series series = new Series("Efficiency");
            series.ChartType = SeriesChartType.Doughnut;

            try
            {
                var machines = await ApiClient.GetListAsync<VendingMachineDto>("vendingmachines");
                int working = machines.Count(m => m.Status == "Работает");
                int total = machines.Count;
                int percent = total > 0 ? (working * 100 / total) : 0;

                lblEfficiencyValue.Text = percent + "%";
                series.Points.AddXY("Работает", working);
                series.Points.AddXY("Прочие", total - working);
            }
            catch
            {
                lblEfficiencyValue.Text = "0%";
            }
            chartEfficiency.Series.Add(series);
            if (chartEfficiency.Series.Count > 0)
            {
                chartEfficiency.Series[0].IsValueShownAsLabel = false;
                chartEfficiency.Series[0]["DoughnutRadius"] = "60";
            }
            return;
        }
        private async Task UpdateStatusChart()
        {
            chartStatus.Series.Clear();
            Series series = new Series("StatusSeries");
            series.ChartType = SeriesChartType.Doughnut;
            try
            {
                var machines = await ApiClient.GetListAsync<VendingMachineDto>("vendingmachines");
                var grouped = machines.GroupBy(m => m.Status)
                                     .Select(g => new { Status = g.Key, Count = g.Count() })
                                     .ToList();
                foreach (var item in grouped)
                {
                    series.Points.AddXY(item.Status, item.Count);
                }
            }
            catch { }
            chartStatus.Series.Add(series);
            if (chartStatus.Series.Count > 0)
            {
                chartStatus.Series[0].IsValueShownAsLabel = true;
                chartStatus.Series[0]["DoughnutRadius"] = "50";
            }
            return;
        }
        private async Task UpdateSummaryLabels()
        {
            try
            {
                var sales = await ApiClient.GetListAsync<SaleDto>("sales");
                var maintenances = await ApiClient.GetListAsync<MaintenanceDto>("maintenances");
                decimal todaySales = sales.Where(s => s.SaleDate.Date == DateTime.Today)
                                          .Sum(s => s.TotalAmount);
                lblSalesValue.Text = todaySales.ToString("N2") + " ₽";
                decimal todayCash = sales.Where(s => s.SaleDate.Date == DateTime.Today
                                                     && s.PaymentMethod == "Наличные")
                                         .Sum(s => s.TotalAmount);
                lblCollectionValue.Text = todayCash.ToString("N2") + " ₽";
                int todayService = maintenances.Count(m => m.MaintenanceDate?.Date == DateTime.Today);
                lblServiceToday.Text = "Обслуживание: " + todayService + " шт.";
                var machines = await ApiClient.GetListAsync<VendingMachineDto>("vendingmachines");
                int needs = machines.Count(m => m.Status == "Не работает"
                                                || m.Status == "В ремонте/на обслуживании");
                lblNeedsService.Text = "Требуют внимания: " + needs + " шт.";
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка сводки: " + ex.Message);
            }
            return;
        }
        private async Task UpdateSalesChart()
        {
            try
            {
                var sales = await ApiClient.GetListAsync<SaleDto>("sales");
                var last10Days = sales.Where(s => s.SaleDate >= DateTime.Now.AddDays(-10))
                                      .GroupBy(s => s.SaleDate.Date)
                                      .OrderBy(g => g.Key)
                                      .ToList();
                DataTable dt = new DataTable();
                dt.Columns.Add("date", typeof(DateTime));
                dt.Columns.Add("total", typeof(decimal));
                foreach (var day in last10Days)
                {
                    decimal total = rbQuantity.Checked
                        ? day.Sum(s => s.Quantity)
                        : day.Sum(s => s.TotalAmount);
                    dt.Rows.Add(day.Key, total);
                }
                chartSales.DataSource = dt;
                chartSales.Series[0].XValueMember = "date";
                chartSales.Series[0].YValueMembers = "total";
                chartSales.Series[0].Name = rbQuantity.Checked ? "Продано штук" : "Сумма (₽)";
                chartSales.DataBind();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка графика: " + ex.Message);
            }
            return;
        }
        private async Task LoadNews()
        {
            try
            {
                var news = await ApiClient.GetListAsync<NewsDto>("news");
                var topNews = news.OrderByDescending(n => n.CreatedAt).Take(5).ToList();
                DataTable dt = new DataTable();
                dt.Columns.Add("Заголовок", typeof(string));
                dt.Columns.Add("Дата", typeof(DateTime));
                foreach (var item in topNews)
                {
                    dt.Rows.Add(item.Title, item.CreatedAt);
                }
                dgvNews.DataSource = dt;
            }
            catch
            {
                dgvNews.DataSource = null;
            }
            return;
        }
        private void rbAmount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAmount.Checked) UpdateSalesChart();
        }
        private void rbQuantity_CheckedChanged(object sender, EventArgs e)
        {
            if (rbQuantity.Checked) UpdateSalesChart();
        }
        private void label1_Click(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void panel3_Paint(object sender, PaintEventArgs e) { }
    }
}
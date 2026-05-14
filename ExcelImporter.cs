using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;
using MySql.Data.MySqlClient;
namespace VendingNetwork.Desktop
{
    public static class ExcelImporter
    {
        public static void ImportUsers(string filePath)
        {
            int addedCount = 0;
            try
            {
                using (XLWorkbook workbook = new XLWorkbook(filePath))
                {
                    IXLWorksheet worksheet = workbook.Worksheet(1);
                    var rows = worksheet.RangeUsed().RowsUsed();
                    using (var conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        foreach (var row in rows)
                        {
                            if (row.RowNumber() == 1) continue;
                            string fullName = row.Cell(2).GetString().Trim();
                            string contacts = row.Cell(3).GetString().Trim();
                            string roleName = row.Cell(4).GetString().Trim();
                            if (string.IsNullOrEmpty(fullName)) continue;
                            string email = contacts.Split(',')[0].Trim();
                            int roleId = roleName == "Администратор" ? 1 : 2;
                            string defaultPasswordHash = SecurityHelper.HashPassword("12345");
                            string checkSql = "SELECT COUNT(*) FROM users WHERE email = @email";
                            MySqlCommand checkCmd = new MySqlCommand(checkSql, conn);
                            checkCmd.Parameters.AddWithValue("@email", email);
                            int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (exists == 0)
                            {
                                string insertSql = "INSERT INTO users (email, password_hash, full_name, role_id) VALUES (@email, @hash, @name, @role)";
                                MySqlCommand insertCmd = new MySqlCommand(insertSql, conn);
                                insertCmd.Parameters.AddWithValue("@email", email);
                                insertCmd.Parameters.AddWithValue("@hash", defaultPasswordHash);
                                insertCmd.Parameters.AddWithValue("@name", fullName);
                                insertCmd.Parameters.AddWithValue("@role", roleId);
                                insertCmd.ExecuteNonQuery();
                                addedCount++;
                            }
                        }
                    }
                }
                NotificationManager.Show($"Импорт завершен! Добавлено: {addedCount} чел.", ToastForm.ToastType.Info);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при импорте: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static void ImportMachines(string filePath)
        {
            int count = 0;
            try
            {
                using (XLWorkbook wb = new XLWorkbook(filePath))
                {
                    var rows = wb.Worksheet(1).RangeUsed().RowsUsed();
                    using (var conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        foreach (var row in rows)
                        {
                            if (row.RowNumber() == 1) continue;
                            string sql = "INSERT IGNORE INTO vendingmachines (id, location_address, model_name, serial_number, status) VALUES (@id, @loc, @mod, @sn, @status)";
                            MySqlCommand cmd = new MySqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@id", row.Cell(1).GetValue<int>());
                            cmd.Parameters.AddWithValue("@loc", row.Cell(2).GetString());
                            cmd.Parameters.AddWithValue("@mod", row.Cell(3).GetString());
                            cmd.Parameters.AddWithValue("@sn", row.Cell(6).GetString());
                            cmd.Parameters.AddWithValue("@status", row.Cell(16).GetString());
                            count += cmd.ExecuteNonQuery();
                        }
                    }
                }
                NotificationManager.Show($"Импорт автоматов: {count} шт.", ToastForm.ToastType.Info);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
        public static void ImportProducts(string filePath)
        {
            int count = 0;
            try
            {
                using (XLWorkbook wb = new XLWorkbook(filePath))
                {
                    var rows = wb.Worksheet(1).RangeUsed().RowsUsed();
                    using (var conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        foreach (var row in rows)
                        {
                            if (row.RowNumber() == 1) continue;
                            string sql = "INSERT IGNORE INTO products (id, name, price) VALUES (@id, @name, @price)";
                            MySqlCommand cmd = new MySqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@id", row.Cell(1).GetValue<int>());
                            cmd.Parameters.AddWithValue("@name", row.Cell(2).GetString());
                            cmd.Parameters.AddWithValue("@price", row.Cell(4).GetValue<decimal>());
                            count += cmd.ExecuteNonQuery();
                        }
                    }
                }
                NotificationManager.Show($"Импорт товаров: {count} шт.", ToastForm.ToastType.Info);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
        public static void ImportSales(string filePath)
        {
            int count = 0;
            try
            {
                using (XLWorkbook wb = new XLWorkbook(filePath))
                {
                    var rows = wb.Worksheet(1).RangeUsed().RowsUsed();
                    using (var conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        foreach (var row in rows)
                        {
                            if (row.RowNumber() == 1) continue;
                            string sql = "INSERT IGNORE INTO sales (id, machine_id, product_id, quantity, total_amount, sale_date, payment_method) VALUES (@id, @mid, @pid, @qty, @sum, @date, @pay)";
                            MySqlCommand cmd = new MySqlCommand(sql, conn);
                            cmd.Parameters.AddWithValue("@id", row.Cell(1).GetValue<int>());
                            cmd.Parameters.AddWithValue("@mid", row.Cell(2).GetValue<int>());
                            cmd.Parameters.AddWithValue("@pid", row.Cell(3).GetValue<int>());
                            cmd.Parameters.AddWithValue("@qty", row.Cell(4).GetValue<int>());
                            cmd.Parameters.AddWithValue("@sum", row.Cell(5).GetValue<decimal>());
                            DateTime saleDate;
                            if (row.Cell(6).TryGetValue<DateTime>(out saleDate))
                            {
                                cmd.Parameters.AddWithValue("@date", saleDate);
                            }
                            else
                            {
                                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                            }
                            cmd.Parameters.AddWithValue("@pay", row.Cell(7).GetString());
                            count += cmd.ExecuteNonQuery();
                        }
                    }
                }
                NotificationManager.Show($"Импорт продаж: {count} шт.", ToastForm.ToastType.Info);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
    }
}
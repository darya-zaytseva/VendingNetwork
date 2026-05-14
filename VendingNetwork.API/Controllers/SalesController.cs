using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using VendingNetwork.API.Models;
namespace VendingNetwork.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = new List<Sale>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, machine_id, product_id, quantity, total_amount, sale_date, payment_method FROM sales";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Sale
                        {
                            Id = reader.GetInt32("id"),
                            MachineId = reader.GetInt32("machine_id"),
                            ProductId = reader.GetInt32("product_id"),
                            Quantity = reader.GetInt32("quantity"),
                            TotalAmount = reader.GetDecimal("total_amount"),
                            SaleDate = reader.GetDateTime("sale_date"),
                            PaymentMethod = reader.GetString("payment_method")
                        });
                    }
                }
            }
            return Ok(list);
        }
        [HttpPost]
        public IActionResult Create([FromBody] Sale sale)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO sales (machine_id, product_id, quantity, total_amount, sale_date, payment_method) 
                               VALUES (@mid, @pid, @qty, @sum, @date, @pay)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@mid", sale.MachineId);
                cmd.Parameters.AddWithValue("@pid", sale.ProductId);
                cmd.Parameters.AddWithValue("@qty", sale.Quantity);
                cmd.Parameters.AddWithValue("@sum", sale.TotalAmount);
                cmd.Parameters.AddWithValue("@date", sale.SaleDate);
                cmd.Parameters.AddWithValue("@pay", sale.PaymentMethod);
                cmd.ExecuteNonQuery();
                return Ok(new { message = "Продажа добавлена" });
            }
        }
    }
}
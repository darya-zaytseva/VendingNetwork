using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using VendingNetwork.API.Models;
namespace VendingNetwork.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenancesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = new List<Maintenance>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, machine_id, maintenance_date, description, problems, user_id FROM maintenance";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Maintenance
                        {
                            Id = reader.GetInt32("id"),
                            MachineId = reader.IsDBNull(reader.GetOrdinal("machine_id")) ? null : reader.GetInt32("machine_id"),
                            MaintenanceDate = reader.IsDBNull(reader.GetOrdinal("maintenance_date")) ? null : reader.GetDateTime("maintenance_date"),
                            Description = reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString("description"),
                            Problems = reader.IsDBNull(reader.GetOrdinal("problems")) ? null : reader.GetString("problems"),
                            UserId = reader.IsDBNull(reader.GetOrdinal("user_id")) ? null : reader.GetInt32("user_id")
                        });
                    }
                }
            }
            return Ok(list);
        }
        [HttpGet("schedule")]
        public IActionResult GetMaintenanceSchedule([FromQuery] string? model = null)
        {
            var list = new List<object>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT vm.id, vm.model_name, vm.location_address, vm.last_service_date, 
                           f.name as franchisee_name, vm.maintenance_interval_days
                    FROM vendingmachines vm
                    LEFT JOIN franchisees f ON vm.franchisee_id = f.id
                    WHERE vm.last_service_date IS NOT NULL";
                if (!string.IsNullOrEmpty(model))
                    sql += " AND vm.model_name = @model";
                var cmd = new MySqlCommand(sql, conn);
                if (!string.IsNullOrEmpty(model))
                    cmd.Parameters.AddWithValue("@model", model);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var lastDate = reader.GetDateTime("last_service_date");
                    int interval = reader.IsDBNull(reader.GetOrdinal("maintenance_interval_days"))
                        ? 30 : reader.GetInt32("maintenance_interval_days");
                    var nextDate = lastDate.AddDays(interval);
                    var daysLeft = (nextDate - DateTime.Now).TotalDays;
                    string color = daysLeft < 0 ? "red" : daysLeft < 5 ? "yellow" : "green";

                    list.Add(new
                    {
                        id = reader.GetInt32("id"),
                        title = $"{reader.GetString("model_name")} — {reader.GetString("location_address")}",
                        start = nextDate.ToString("yyyy-MM-dd"),
                        color = color,
                        extendedProps = new
                        {
                            franchisee = reader.IsDBNull(reader.GetOrdinal("franchisee_name"))
                                ? "—" : reader.GetString("franchisee_name"),
                            daysLeft = (int)daysLeft,
                            model = reader.GetString("model_name"),   
                            location = reader.GetString("location_address")  
                        }
                    });
                }
            }
            return Ok(list);
        }
        [HttpPost]
        public IActionResult Create([FromBody] Maintenance maintenance)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO maintenance (machine_id, maintenance_date, description, problems, user_id) VALUES (@mid, @date, @desc, @prob, @uid)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@mid", maintenance.MachineId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@date", maintenance.MaintenanceDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@desc", maintenance.Description ?? "");
                cmd.Parameters.AddWithValue("@prob", maintenance.Problems ?? "");
                cmd.Parameters.AddWithValue("@uid", maintenance.UserId ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
                return Ok(new { message = "Обслуживание добавлено" });
            }
        }
    }
}
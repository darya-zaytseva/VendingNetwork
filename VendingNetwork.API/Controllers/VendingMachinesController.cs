using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using VendingNetwork.API.Models;
namespace VendingNetwork.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendingMachinesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = new List<VendingMachine>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT id, name, serial_number, inventory_number, location_address, 
                           model_name, status, installation_date, last_service_date,
                           franchisee_id, modem_id, country, resource_hours,
                           signal_level, load_percent, cash_amount
                    FROM vendingmachines";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new VendingMachine
                        {
                            Id = reader.GetInt32("id"),
                            Name = reader.IsDBNull(reader.GetOrdinal("name")) ? null : reader.GetString("name"),
                            SerialNumber = reader.GetString("serial_number"),
                            InventoryNumber = reader.IsDBNull(reader.GetOrdinal("inventory_number")) ? null : reader.GetString("inventory_number"),
                            LocationAddress = reader.GetString("location_address"),
                            ModelName = reader.GetString("model_name"),
                            Status = reader.IsDBNull(reader.GetOrdinal("status")) ? null : reader.GetString("status"),
                            InstallationDate = reader.IsDBNull(reader.GetOrdinal("installation_date")) ? null : reader.GetDateTime("installation_date"),
                            LastServiceDate = reader.IsDBNull(reader.GetOrdinal("last_service_date")) ? null : reader.GetDateTime("last_service_date"),
                            FranchiseeId = reader.IsDBNull(reader.GetOrdinal("franchisee_id")) ? null : reader.GetInt32("franchisee_id"),
                            ModemId = reader.IsDBNull(reader.GetOrdinal("modem_id")) ? null : reader.GetInt32("modem_id"),
                            Country = reader.IsDBNull(reader.GetOrdinal("country")) ? null : reader.GetString("country"),
                            ResourceHours = reader.IsDBNull(reader.GetOrdinal("resource_hours")) ? 0 : reader.GetInt32("resource_hours"),
                            SignalLevel = reader.IsDBNull(reader.GetOrdinal("signal_level")) ? 0 : reader.GetInt32("signal_level"),
                            LoadPercent = reader.IsDBNull(reader.GetOrdinal("load_percent")) ? 0 : reader.GetInt32("load_percent"),
                            CashAmount = reader.IsDBNull(reader.GetOrdinal("cash_amount")) ? 0 : reader.GetDecimal("cash_amount")
                        });
                    }
                }
            }
            return Ok(list);
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT id, name, serial_number, inventory_number, location_address, 
                           model_name, status, installation_date, last_service_date,
                           franchisee_id, modem_id, country, resource_hours,
                           signal_level, load_percent, cash_amount
                    FROM vendingmachines WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return Ok(new VendingMachine
                        {
                            Id = reader.GetInt32("id"),
                            Name = reader.IsDBNull(reader.GetOrdinal("name")) ? null : reader.GetString("name"),
                            SerialNumber = reader.GetString("serial_number"),
                            InventoryNumber = reader.IsDBNull(reader.GetOrdinal("inventory_number")) ? null : reader.GetString("inventory_number"),
                            LocationAddress = reader.GetString("location_address"),
                            ModelName = reader.GetString("model_name"),
                            Status = reader.IsDBNull(reader.GetOrdinal("status")) ? null : reader.GetString("status"),
                            InstallationDate = reader.IsDBNull(reader.GetOrdinal("installation_date")) ? null : reader.GetDateTime("installation_date"),
                            LastServiceDate = reader.IsDBNull(reader.GetOrdinal("last_service_date")) ? null : reader.GetDateTime("last_service_date"),
                            FranchiseeId = reader.IsDBNull(reader.GetOrdinal("franchisee_id")) ? null : reader.GetInt32("franchisee_id"),
                            ModemId = reader.IsDBNull(reader.GetOrdinal("modem_id")) ? null : reader.GetInt32("modem_id"),
                            Country = reader.IsDBNull(reader.GetOrdinal("country")) ? null : reader.GetString("country"),
                            ResourceHours = reader.IsDBNull(reader.GetOrdinal("resource_hours")) ? 0 : reader.GetInt32("resource_hours"),
                            SignalLevel = reader.IsDBNull(reader.GetOrdinal("signal_level")) ? 0 : reader.GetInt32("signal_level"),
                            LoadPercent = reader.IsDBNull(reader.GetOrdinal("load_percent")) ? 0 : reader.GetInt32("load_percent"),
                            CashAmount = reader.IsDBNull(reader.GetOrdinal("cash_amount")) ? 0 : reader.GetDecimal("cash_amount")
                        });
                    }
                }
            }
            return NotFound();
        }
        [HttpPost("emulate")]
        public IActionResult Emulate()
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    MySqlCommand checkCmd = new MySqlCommand("SELECT COUNT(*) FROM vendingmachines", conn);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count == 0)
                    {
                        return BadRequest(new { error = "Таблица vendingmachines пуста. Добавьте автоматы перед эмуляцией." });
                    }
                    string sql = @"
                UPDATE vendingmachines 
                SET signal_level = FLOOR(10 + RAND() * 90),
                    load_percent = FLOOR(5 + RAND() * 95),
                    cash_amount = ROUND(RAND() * 8000, 2),
                    status = CASE 
                        WHEN RAND() < 0.7 THEN 'Работает'
                        WHEN RAND() < 0.85 THEN 'Вышел из строя'
                        ELSE 'В ремонте/на обслуживании'
                    END
                WHERE id > 0";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    int updated = cmd.ExecuteNonQuery();
                    return Ok(new { message = "Эмуляция выполнена", updatedRows = updated });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost]
        public IActionResult Create([FromBody] VendingMachine machine)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        INSERT INTO vendingmachines 
                        (name, serial_number, inventory_number, location_address, model_name, status, 
                         installation_date, franchisee_id, modem_id, country, resource_hours,
                         signal_level, load_percent, cash_amount)
                        VALUES 
                        (@name, @sn, @inv, @addr, @model, @status, @instDate, @frid, @mid, @country, @res, @sig, @load, @cash)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", machine.Name ?? "");
                    cmd.Parameters.AddWithValue("@sn", machine.SerialNumber);
                    cmd.Parameters.AddWithValue("@inv", machine.InventoryNumber ?? "");
                    cmd.Parameters.AddWithValue("@addr", machine.LocationAddress);
                    cmd.Parameters.AddWithValue("@model", machine.ModelName);
                    cmd.Parameters.AddWithValue("@status", machine.Status ?? "Работает");
                    cmd.Parameters.AddWithValue("@instDate", machine.InstallationDate ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@frid", machine.FranchiseeId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@mid", machine.ModemId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@country", machine.Country ?? "Россия");
                    cmd.Parameters.AddWithValue("@res", machine.ResourceHours);
                    cmd.Parameters.AddWithValue("@sig", machine.SignalLevel);
                    cmd.Parameters.AddWithValue("@load", machine.LoadPercent);
                    cmd.Parameters.AddWithValue("@cash", machine.CashAmount);
                    cmd.ExecuteNonQuery();
                    return Ok(new { message = "Автомат добавлен", id = cmd.LastInsertedId });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] VendingMachine machine)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        UPDATE vendingmachines 
                        SET name=@name, serial_number=@sn, inventory_number=@inv, 
                            location_address=@addr, model_name=@model, status=@status,
                            franchisee_id=@frid, modem_id=@mid, country=@country, resource_hours=@res,
                            signal_level=@sig, load_percent=@load, cash_amount=@cash
                        WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", machine.Name ?? "");
                    cmd.Parameters.AddWithValue("@sn", machine.SerialNumber);
                    cmd.Parameters.AddWithValue("@inv", machine.InventoryNumber ?? "");
                    cmd.Parameters.AddWithValue("@addr", machine.LocationAddress);
                    cmd.Parameters.AddWithValue("@model", machine.ModelName);
                    cmd.Parameters.AddWithValue("@status", machine.Status);
                    cmd.Parameters.AddWithValue("@frid", machine.FranchiseeId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@mid", machine.ModemId ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@country", machine.Country ?? "Россия");
                    cmd.Parameters.AddWithValue("@res", machine.ResourceHours);
                    cmd.Parameters.AddWithValue("@sig", machine.SignalLevel);
                    cmd.Parameters.AddWithValue("@load", machine.LoadPercent);
                    cmd.Parameters.AddWithValue("@cash", machine.CashAmount);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0) return Ok(new { message = "Автомат обновлен" });
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand("DELETE FROM vendingmachines WHERE id=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0) return Ok(new { message = "Автомат удален" });
                return NotFound();
            }
        }
        [HttpPost("import-csv")]
        public async Task<IActionResult> ImportCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Файл не выбран" });
            int imported = 0;
            using var reader = new StreamReader(file.OpenReadStream(), System.Text.Encoding.UTF8);
            string? line;
            int lineNum = 0;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                lineNum++;
                if (lineNum == 1) continue;
                var parts = line.Split(';');
                if (parts.Length < 6)
                    return BadRequest(new { error = $"Строка {lineNum}: меньше 6 полей" });
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var check = new MySqlCommand("SELECT COUNT(*) FROM vendingmachines WHERE serial_number=@sn", conn);
                    check.Parameters.AddWithValue("@sn", parts[1]);
                    if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        return BadRequest(new { error = $"Строка {lineNum}: дубль серийного номера" });
                }
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new MySqlCommand(@"
                INSERT INTO vendingmachines (name, serial_number, location_address, model_name, status, country) 
                VALUES (@name, @sn, @addr, @model, @status, @country)", conn);
                    cmd.Parameters.AddWithValue("@name", parts[0]);
                    cmd.Parameters.AddWithValue("@sn", parts[1]);
                    cmd.Parameters.AddWithValue("@addr", parts[2]);
                    cmd.Parameters.AddWithValue("@model", parts[3]);
                    cmd.Parameters.AddWithValue("@status", parts[4]);
                    cmd.Parameters.AddWithValue("@country", parts[5]);
                    cmd.ExecuteNonQuery();
                    imported++;
                }
            }
            return Ok(new { imported = imported });
        }
    }
}
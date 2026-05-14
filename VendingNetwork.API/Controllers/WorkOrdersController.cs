using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
namespace VendingNetwork.API.Controllers
{
    public class WorkOrder
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public int? EmployeeId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string Status { get; set; } = "Новая";
        public string Priority { get; set; } = "Обычный";
        public string Description { get; set; } = "";
    }

    [ApiController]
    [Route("api/[controller]")]
    public class WorkOrdersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var start = DateTime.Now.AddDays(-(int)DateTime.Now.DayOfWeek + 1);
            var end = start.AddDays(7);
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var cmd = new MySqlCommand(@"
                SELECT wo.id, wo.machine_id, wo.employee_id, wo.scheduled_date, 
                       wo.status, wo.priority, wo.description,
                       vm.model_name, u.full_name as employee_name
                FROM workorders wo
                JOIN vendingmachines vm ON wo.machine_id = vm.id
                LEFT JOIN users u ON wo.employee_id = u.id
                WHERE wo.scheduled_date BETWEEN @start AND @end", conn);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);
            var list = new List<object>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new
                {
                    id = reader.GetInt32("id"),
                    title = $"{reader.GetString("model_name")} — {reader.GetString("status")}",
                    start = reader.GetDateTime("scheduled_date").ToString("yyyy-MM-dd"),
                    color = reader.GetString("priority") == "Авария" ? "#dc3545" : "#0d6efd",
                    extendedProps = new
                    {
                        machineId = reader.GetInt32("machine_id"),
                        employeeId = reader.IsDBNull(reader.GetOrdinal("employee_id"))
                            ? (int?)null : reader.GetInt32("employee_id"),
                        priority = reader.GetString("priority"),
                        status = reader.GetString("status")
                    }
                });
            }
            return Ok(list);
        }
        [HttpPost("assign")]
        public IActionResult AssignTask([FromBody] WorkOrder order)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            var modelCmd = new MySqlCommand(
                "SELECT model_name FROM vendingmachines WHERE id = @mid", conn);
            modelCmd.Parameters.AddWithValue("@mid", order.MachineId);
            var machineModel = modelCmd.ExecuteScalar()?.ToString();
            if (string.IsNullOrEmpty(machineModel))
                return BadRequest(new { error = "Торговый автомат не найден" });
            if (!order.EmployeeId.HasValue)
            {
                order.EmployeeId = FindBestEmployee(conn, machineModel, order.ScheduledDate);
                if (!order.EmployeeId.HasValue)
                    return BadRequest(new { error = "Нет доступных сотрудников для данной модели" });
            }
            else
            {
                if (!CanServiceModel(conn, order.EmployeeId.Value, machineModel))
                    return BadRequest(new { error = "Сотрудник не обслуживает данную модель" });
            }
            if (order.Priority == "Авария")
                order.ScheduledDate = DateTime.Now.Date;
            var weekStart = order.ScheduledDate.AddDays(-(int)order.ScheduledDate.DayOfWeek + 1);
            var weekEnd = weekStart.AddDays(7);
            var weekCmd = new MySqlCommand(@"
                SELECT COUNT(*) FROM workorders 
                WHERE employee_id = @emp AND scheduled_date BETWEEN @wstart AND @wend", conn);
            weekCmd.Parameters.AddWithValue("@emp", order.EmployeeId);
            weekCmd.Parameters.AddWithValue("@wstart", weekStart);
            weekCmd.Parameters.AddWithValue("@wend", weekEnd);
            if (Convert.ToInt32(weekCmd.ExecuteScalar()) >= 15)
                return BadRequest(new { error = "Перегрузка: у сотрудника уже 15 задач в неделю" });
            var dateToAssign = order.ScheduledDate;
            while (true)
            {
                var dayCmd = new MySqlCommand(@"
                    SELECT COUNT(*) FROM workorders 
                    WHERE employee_id = @emp AND DATE(scheduled_date) = DATE(@date)", conn);
                dayCmd.Parameters.AddWithValue("@emp", order.EmployeeId);
                dayCmd.Parameters.AddWithValue("@date", dateToAssign);
                var dayCount = Convert.ToInt32(dayCmd.ExecuteScalar());
                if (dayCount < 4) break;
                dateToAssign = dateToAssign.AddDays(1);
                if ((dateToAssign - order.ScheduledDate).TotalDays > 7)
                    return BadRequest(new { error = "Не удалось назначить в пределах недели: перегрузка" });
            }
            order.ScheduledDate = dateToAssign;
            var cmd = new MySqlCommand(@"
                INSERT INTO workorders (machine_id, employee_id, scheduled_date, status, priority, description)
                VALUES (@mid, @emp, @date, @status, @priority, @desc)", conn);
            cmd.Parameters.AddWithValue("@mid", order.MachineId);
            cmd.Parameters.AddWithValue("@emp", order.EmployeeId);
            cmd.Parameters.AddWithValue("@date", order.ScheduledDate);
            cmd.Parameters.AddWithValue("@status", order.Status);
            cmd.Parameters.AddWithValue("@priority", order.Priority);
            cmd.Parameters.AddWithValue("@desc", order.Description ?? "");
            cmd.ExecuteNonQuery();
            return Ok(new
            {
                message = "Заявка создана",
                id = cmd.LastInsertedId,
                assignedDate = order.ScheduledDate.ToString("yyyy-MM-dd")
            });
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] WorkOrder order)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            if (order.EmployeeId.HasValue)
            {
                var modelCmd = new MySqlCommand(
                    "SELECT model_name FROM vendingmachines WHERE id = @mid", conn);
                modelCmd.Parameters.AddWithValue("@mid", order.MachineId);
                var machineModel = modelCmd.ExecuteScalar()?.ToString();
                if (!string.IsNullOrEmpty(machineModel) &&
                    !CanServiceModel(conn, order.EmployeeId.Value, machineModel))
                    return BadRequest(new { error = "Сотрудник не обслуживает данную модель" });
            }
            var cmd = new MySqlCommand(@"
                UPDATE workorders 
                SET machine_id = @mid, employee_id = @emp, scheduled_date = @date,
                    status = @status, priority = @priority, description = @desc
                WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@mid", order.MachineId);
            cmd.Parameters.AddWithValue("@emp", order.EmployeeId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@date", order.ScheduledDate);
            cmd.Parameters.AddWithValue("@status", order.Status);
            cmd.Parameters.AddWithValue("@priority", order.Priority);
            cmd.Parameters.AddWithValue("@desc", order.Description ?? "");
            if (cmd.ExecuteNonQuery() > 0)
                return Ok(new { message = "Заявка обновлена" });
            return NotFound();
        }
        [HttpPost("save-schedule")]
        public IActionResult SaveSchedule([FromBody] List<int> orderIds)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            int updatedOrders = 0;
            int updatedMachines = 0;

            foreach (var id in orderIds)
            {
                var updOrder = new MySqlCommand(@"
                    UPDATE workorders SET status = 'В работе' WHERE id = @id", conn);
                updOrder.Parameters.AddWithValue("@id", id);
                updatedOrders += updOrder.ExecuteNonQuery();
                var updMachine = new MySqlCommand(@"
                    UPDATE vendingmachines vm
                    JOIN workorders wo ON vm.id = wo.machine_id
                    SET vm.status = 'В ремонте/на обслуживании'
                    WHERE wo.id = @id", conn);
                updMachine.Parameters.AddWithValue("@id", id);
                updatedMachines += updMachine.ExecuteNonQuery();
            }
            return Ok(new
            {
                message = "Статусы обновлены",
                updatedOrders,
                updatedMachines
            });
        }
        private bool CanServiceModel(MySqlConnection conn, int userId, string model)
        {
            var cmd = new MySqlCommand(@"
                SELECT COUNT(*) FROM user_models 
                WHERE user_id = @uid AND model_name = @model", conn);
            cmd.Parameters.AddWithValue("@uid", userId);
            cmd.Parameters.AddWithValue("@model", model);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }
        private int? FindBestEmployee(MySqlConnection conn, string model, DateTime date)
        {
            var cmd = new MySqlCommand(@"
                SELECT u.id, 
                       (SELECT COUNT(*) FROM workorders 
                        WHERE employee_id = u.id AND DATE(scheduled_date) = DATE(@date)) as day_load,
                       (SELECT COUNT(*) FROM workorders 
                        WHERE employee_id = u.id AND scheduled_date BETWEEN @wstart AND @wend) as week_load
                FROM users u
                JOIN user_models um ON u.id = um.user_id
                WHERE um.model_name = @model
                ORDER BY week_load ASC, day_load ASC
                LIMIT 1", conn);
            cmd.Parameters.AddWithValue("@model", model);
            cmd.Parameters.AddWithValue("@date", date);
            var weekStart = date.AddDays(-(int)date.DayOfWeek + 1);
            cmd.Parameters.AddWithValue("@wstart", weekStart);
            cmd.Parameters.AddWithValue("@wend", weekStart.AddDays(7));
            using var r = cmd.ExecuteReader();
            if (r.Read())
            {
                var id = r.GetInt32("id");
                var weekLoad = r.GetInt32("week_load");
                if (weekLoad >= 15) return null;
                return id;
            }
            return null;
        }
    }
}
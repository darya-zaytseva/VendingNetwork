using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using VendingNetwork.API.Models;
namespace VendingNetwork.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = new List<User>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, full_name, email, phone, role_id, photo_path FROM users";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new User
                        {
                            Id = reader.GetInt32("id"),
                            FullName = reader.GetString("full_name"),
                            Email = reader.GetString("email"),
                            Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? null : reader.GetString("phone"),
                            RoleId = reader.GetInt32("role_id"),
                            PhotoPath = reader.IsDBNull(reader.GetOrdinal("photo_path")) ? null : reader.GetString("photo_path")
                        });
                    }
                }
            }
            foreach (var u in list)
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand("SELECT model_name FROM user_models WHERE user_id = @uid", conn);
                cmd.Parameters.AddWithValue("@uid", u.Id);
                using var r = cmd.ExecuteReader();
                while (r.Read()) u.ServiceableModels.Add(r.GetString("model_name"));
            }
            return Ok(list);
        }
        [HttpPost]
        public IActionResult Create([FromBody] User user)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO users (full_name, email, phone, role_id) VALUES (@name, @email, @phone, @role)";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", user.FullName);
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@phone", user.Phone ?? "");
                cmd.Parameters.AddWithValue("@role", user.RoleId);
                cmd.ExecuteNonQuery();
                return Ok(new { message = "Пользователь добавлен" });
            }
        }
    }
}
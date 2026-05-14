using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
namespace VendingNetwork.API.Controllers
{
    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                return BadRequest(new { error = "Email и пароль обязательны" });
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, full_name, email, password_hash, role_id FROM users WHERE email = @email";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@email", request.Email);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int id = reader.GetInt32("id");
                        string fullName = reader.GetString("full_name");
                        string email = reader.GetString("email");
                        string hash = reader.GetString("password_hash");
                        int roleId = reader.GetInt32("role_id");
                        bool verified = BCrypt.Net.BCrypt.Verify(request.Password, hash);
                        if (!verified)
                            return Unauthorized(new { error = "Неверный пароль" });
                        string token = Guid.NewGuid().ToString("N");
                        return Ok(new
                        {
                            token = token,
                            fullName = fullName,
                            roleId = roleId
                        });
                    }
                }
            }
            return Unauthorized(new { error = "Пользователь не найден" });
        }

    }
}
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using VendingNetwork.API.Models;
namespace VendingNetwork.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = new List<News>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, title, content, created_at FROM news ORDER BY created_at DESC";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new News
                        {
                            Id = reader.GetInt32("id"),
                            Title = reader.GetString("title"),
                            Content = reader.IsDBNull(reader.GetOrdinal("content")) ? null : reader.GetString("content"),
                            CreatedAt = reader.GetDateTime("created_at")
                        });
                    }
                }
            }
            return Ok(list);
        }
    }
    public class News
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
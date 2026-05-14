using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using VendingNetwork.API.Models;
namespace VendingNetwork.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FranchiseesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = new List<Franchisee>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT id, name FROM franchisees ORDER BY name";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Franchisee
                        {
                            Id = reader.GetInt32("id"),
                            Name = reader.GetString("name")
                        });
                    }
                }
            }
            return Ok(list);
        }
    }
}
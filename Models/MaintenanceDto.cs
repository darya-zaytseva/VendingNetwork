using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace VendingNetwork.Desktop.Models
{
    public class MaintenanceDto
    {
        public int Id { get; set; }
        public int? MachineId { get; set; }
        public DateTime? MaintenanceDate { get; set; }
        public string Description { get; set; }
        public string Problems { get; set; }
        public int? UserId { get; set; }
    }
}
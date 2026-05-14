namespace VendingNetwork.API.Models
{
    public class Maintenance
    {
        public int Id { get; set; }
        public int? MachineId { get; set; }
        public DateTime? MaintenanceDate { get; set; }
        public string Description { get; set; }
        public string Problems { get; set; }
        public int? UserId { get; set; }
    }
}
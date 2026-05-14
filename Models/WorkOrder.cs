namespace VendingNetwork.Web.Models
{
    public class WorkOrder
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public string MachineName { get; set; } = "";
        public int? EmployeeId { get; set; }
        public string EmployeeName { get; set; } = "";
        public DateTime ScheduledDate { get; set; }
        public string Status { get; set; } = "Новая";
        public string Priority { get; set; } = "Обычный";
        public string Description { get; set; } = "";
        public string MachineModel { get; set; } = "";
    }
}
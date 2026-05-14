namespace VendingNetwork.Web.Models
{
    public class MaintenanceEvent
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Start { get; set; } = "";
        public string Color { get; set; } = "";
        public string Franchisee { get; set; } = "";
        public int DaysLeft { get; set; }
        public string Model { get; set; } = "";
        public string Location { get; set; } = "";
    }
}
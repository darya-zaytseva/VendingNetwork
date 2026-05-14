namespace VendingNetwork.Web.Models
{
    public class VendingMachine
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string SerialNumber { get; set; } = "";
        public string InventoryNumber { get; set; } = "";
        public string ModelName { get; set; } = "";
        public string LocationAddress { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime? InstallationDate { get; set; }
        public DateTime? LastServiceDate { get; set; }
        public int? FranchiseeId { get; set; }
        public string? FranchiseeName { get; set; }
        public int? ModemId { get; set; }
        public string Country { get; set; } = "";
        public int ResourceHours { get; set; }
        public int SignalLevel { get; set; }
        public int LoadPercent { get; set; }
        public decimal CashAmount { get; set; }
        public string ConnectionType { get; set; } = "";
        public string ExtraStatus { get; set; } = "";
    }
}
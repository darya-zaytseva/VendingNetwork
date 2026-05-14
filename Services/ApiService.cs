using System.Net.Http.Json;
using System.Text.Json;
using VendingNetwork.Web.Models;
namespace VendingNetwork.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        public ApiService(HttpClient http) => _http = http;
        public async Task<List<VendingMachine>> GetMachinesAsync()
        {
            try { return await _http.GetFromJsonAsync<List<VendingMachine>>("vendingmachines") ?? new(); }
            catch (Exception ex) { Console.WriteLine("GetMachines error: " + ex.Message); return new(); }
        }
        public async Task<VendingMachine?> GetMachineByIdAsync(int id)
        {
            try { return await _http.GetFromJsonAsync<VendingMachine>($"vendingmachines/{id}"); }
            catch { return null; }
        }
        public async Task<HttpResponseMessage> ImportCsvAsync(Stream stream, string fileName)
        {
            var content = new MultipartFormDataContent();
            content.Add(new StreamContent(stream), "file", fileName);
            return await _http.PostAsync("vendingmachines/import-csv", content);
        }
        public async Task<List<User>> GetUsersAsync()
        {
            try { return await _http.GetFromJsonAsync<List<User>>("users") ?? new(); }
            catch (Exception ex) { Console.WriteLine("GetUsers error: " + ex.Message); return new(); }
        }
        public async Task<List<MaintenanceEvent>> GetMaintenanceScheduleAsync(string? model = null)
        {
            try
            {
                var url = "maintenances/schedule";
                if (!string.IsNullOrEmpty(model)) url += $"?model={Uri.EscapeDataString(model)}";
                return await _http.GetFromJsonAsync<List<MaintenanceEvent>>(url) ?? new();
            }
            catch (Exception ex) { Console.WriteLine("GetMaintenance error: " + ex.Message); return new(); }
        }
        public async Task<List<WorkOrder>> GetWorkOrdersAsync()
        {
            try
            {
                var json = await _http.GetStringAsync("workorders");
                Console.WriteLine("WorkOrders JSON: " + json.Substring(0, Math.Min(200, json.Length)));
                using var doc = JsonDocument.Parse(json);
                var list = new List<WorkOrder>();
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    list.Add(new WorkOrder
                    {
                        Id = el.GetProperty("id").GetInt32(),
                        MachineName = el.TryGetProperty("title", out var t) ? t.GetString()! : "",
                        ScheduledDate = el.TryGetProperty("start", out var s) && DateTime.TryParse(s.GetString(), out var d) ? d : DateTime.Now,
                        Status = el.TryGetProperty("extendedProps", out var ep) && ep.TryGetProperty("status", out var st)
                            ? st.GetString()! : "Новая",
                        Priority = ep.TryGetProperty("priority", out var p) ? p.GetString()! : "Обычный",
                        EmployeeId = ep.TryGetProperty("employeeId", out var eid) && eid.ValueKind != JsonValueKind.Null
                            ? eid.GetInt32() : null
                    });
                }
                return list;
            }
            catch (Exception ex) { Console.WriteLine("GetWorkOrders error: " + ex.Message); return new(); }
        }
        public async Task<(bool success, string msg)> CreateWorkOrderAsync(WorkOrder o)
        {
            try
            {
                var res = await _http.PostAsJsonAsync("workorders/assign", o);
                var body = await res.Content.ReadAsStringAsync();
                return (res.IsSuccessStatusCode, body);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }
        public async Task<(bool success, string msg)> UpdateWorkOrderAsync(WorkOrder o)
        {
            try
            {
                var res = await _http.PutAsJsonAsync($"workorders/{o.Id}", o);
                return (res.IsSuccessStatusCode, await res.Content.ReadAsStringAsync());
            }
            catch (Exception ex) { return (false, ex.Message); }
        }
        public async Task<(bool success, string msg)> SaveScheduleAsync(List<int> orderIds)
        {
            try
            {
                var res = await _http.PostAsJsonAsync("workorders/save-schedule", orderIds);
                return (res.IsSuccessStatusCode, await res.Content.ReadAsStringAsync());
            }
            catch (Exception ex) { return (false, ex.Message); }
        }
        public async Task<List<Franchisee>> GetFranchiseesAsync()
        {
            try { return await _http.GetFromJsonAsync<List<Franchisee>>("franchisees") ?? new(); }
            catch { return new(); }
        }
    }
    public class Franchisee
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}
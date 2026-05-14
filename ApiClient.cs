using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
namespace VendingNetwork.Desktop
{
    public static class ApiClient
    {
        private static readonly HttpClient client = new HttpClient();
        private static string baseUrl = "https://localhost:7112/api/";
        private static string jwtToken = "";
        static ApiClient()
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        }
        public static void SetToken(string token)
        {
            jwtToken = token;
            client.DefaultRequestHeaders.Remove("Authorization");
            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
        }
        public static async Task<List<T>> GetListAsync<T>(string endpoint)
        {
            try
            {
                var response = await client.GetAsync(baseUrl + endpoint);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<T>>(json);
            }
            catch (HttpRequestException httpEx)
            {
                throw new Exception($"API GET ошибка ({endpoint}): Нет связи с сервером. Проверьте, что API запущено на {baseUrl}. Ошибка: {httpEx.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"API GET ошибка ({endpoint}): {ex.Message}");
            }
        }
        public static async Task<T> GetAsync<T>(string endpoint)
        {
            try
            {
                var response = await client.GetAsync(baseUrl + endpoint);
                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch (HttpRequestException httpEx)
            {
                throw new Exception($"API GET ошибка ({endpoint}): Нет связи с сервером. Проверьте, что API запущено. Ошибка: {httpEx.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"API GET ошибка ({endpoint}): {ex.Message}");
            }
        }
        public static async Task<T> PostAsync<T>(string endpoint, object data)
        {
            try
            {
                string json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(baseUrl + endpoint, content);
                response.EnsureSuccessStatusCode();
                string resultJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(resultJson);
            }
            catch (HttpRequestException httpEx)
            {
                throw new Exception($"API POST ошибка ({endpoint}): Нет связи с сервером. Проверьте, что API запущено на {baseUrl}. Ошибка: {httpEx.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"API POST ошибка ({endpoint}): {ex.Message}");
            }
        }
        public static async Task PutAsync(string endpoint, object data)
        {
            try
            {
                string json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PutAsync(baseUrl + endpoint, content);
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException httpEx)
            {
                throw new Exception($"API PUT ошибка ({endpoint}): Нет связи с сервером. Проверьте, что API запущено. Ошибка: {httpEx.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"API PUT ошибка ({endpoint}): {ex.Message}");
            }
        }
        public static async Task DeleteAsync(string endpoint)
        {
            try
            {
                var response = await client.DeleteAsync(baseUrl + endpoint);
                response.EnsureSuccessStatusCode();
            }
            catch (HttpRequestException httpEx)
            {
                throw new Exception($"API DELETE ошибка ({endpoint}): Нет связи с сервером. Проверьте, что API запущено. Ошибка: {httpEx.Message}");
            }
            catch (Exception ex)
            {
                throw new Exception($"API DELETE ошибка ({endpoint}): {ex.Message}");
            }
        }
    }
}
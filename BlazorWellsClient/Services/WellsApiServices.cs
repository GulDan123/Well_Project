using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using BlazorWellsClient.Models; 

namespace BlazorWellsClient.Services
{
   
    public class WellDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double FlowRate { get; set; }
        public string WellType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public double? WaterCut { get; set; }
        public string NgduName { get; set; } = "-";
        public string CdngName { get; set; } = "-";
        public string WellPadName { get; set; } = "-";
    }

    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
    }

    public class WellsApiService
    {
        private readonly HttpClient _http;

        public WellsApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<Well?> GetWellByIdAsync(int id)
        {
            try
            {
                return await _http.GetFromJsonAsync<Well>($"api/well/{id}");
            }
            catch
            {
                return null;
            }
        }

        public async Task<Well?> CreateWellAsync(Well well)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/well", well);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<Well>();
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<PagedResult<WellDto>> GetRadzenWellsAsync(
    int skip, int top, string? sortBy, bool descending, int? ngduId,
    string? wellSearch = null, string? ngduSearch = null,
    string? cdngSearch = null, string? wellPadSearch = null,
    string? typeSearch = null, string? statusSearch = null,
    string? flowRateSearch = null, string? waterCutSearch = null)
        {
            var url = $"api/well/radzen?skip={skip}&top={top}&descending={descending.ToString().ToLower()}";

            if (ngduId.HasValue) url += $"&ngduId={ngduId.Value}";
            if (!string.IsNullOrWhiteSpace(wellSearch)) url += $"&wellSearch={Uri.EscapeDataString(wellSearch)}";
            if (!string.IsNullOrWhiteSpace(ngduSearch)) url += $"&ngduSearch={Uri.EscapeDataString(ngduSearch)}";
            if (!string.IsNullOrWhiteSpace(cdngSearch)) url += $"&cdngSearch={Uri.EscapeDataString(cdngSearch)}";
            if (!string.IsNullOrWhiteSpace(wellPadSearch)) url += $"&wellPadSearch={Uri.EscapeDataString(wellPadSearch)}";

            // Передаем новые фильтры на сервер
            if (!string.IsNullOrWhiteSpace(typeSearch)) url += $"&wellTypeSearch={Uri.EscapeDataString(typeSearch)}";
            if (!string.IsNullOrWhiteSpace(statusSearch)) url += $"&statusSearch={Uri.EscapeDataString(statusSearch)}";
            if (!string.IsNullOrWhiteSpace(flowRateSearch)) url += $"&flowRateSearch={Uri.EscapeDataString(flowRateSearch)}";
            if (!string.IsNullOrWhiteSpace(waterCutSearch)) url += $"&waterCutSearch={Uri.EscapeDataString(waterCutSearch)}";

            if (!string.IsNullOrWhiteSpace(sortBy)) url += $"&sortBy={Uri.EscapeDataString(sortBy)}";

            return await _http.GetFromJsonAsync<PagedResult<WellDto>>(url) ?? new PagedResult<WellDto>();
        }




        public async Task<bool> PatchWellAsync(int id, UpdateWellDto dto)
        {
            try
            {
                var response = await _http.PatchAsJsonAsync($"api/well/{id}", dto);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteWellAsync(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"api/well/{id}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
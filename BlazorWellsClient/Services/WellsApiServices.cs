using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using BlazorWellsClient.Models;

namespace BlazorWellsClient.Services
{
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


        public async Task<PagedResult<Well>> GetPagedWellsAsync(int page, int pageSize, string? search, int? ngduId = null)
        {
            try
            {
               
                var url = $"api/well?page={page}&pageSize={pageSize}&search={Uri.EscapeDataString(search ?? "")}";

                
                if (ngduId.HasValue)
                {
                    url += $"&ngduId={ngduId.Value}";
                }

                var response = await _http.GetFromJsonAsync<PagedResult<Well>>(url);
                return response ?? new PagedResult<Well>();
            }
            catch
            {
                
                return new PagedResult<Well>();
            }
        }

        public async Task<List<Well>> GetAllWellsAsync()
        {
            try
            {
                var result = await _http.GetFromJsonAsync<PagedResult<Well>>("api/well?page=0&pageSize=1000");
                return result?.Items ?? new List<Well>();
            }
            catch
            {
                return new List<Well>();
            }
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

        public async Task<List<Well>> GetWellsByNameAsync(string name)
        {
            try
            {
                var response = await _http.GetFromJsonAsync<List<Well>>($"api/well/byname?name={Uri.EscapeDataString(name)}");
                return response ?? new List<Well>();
            }
            catch
            {
                return new List<Well>();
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
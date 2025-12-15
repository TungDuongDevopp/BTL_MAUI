using System.Net.Http.Json;
using NganSach.Core.DTOs.DoiTuong;

namespace NganSach.UI.Services;

public class DoiTuongApiService
{
    private readonly HttpClient _http;

    public DoiTuongApiService()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("http://192.168.1.2:5020/")
        };
    }

    // ======================
    // GET ALL
    // ======================
    public async Task<List<DoiTuongResponse>> GetAllAsync()
    {
        try
        {
            var list = await _http.GetFromJsonAsync<List<DoiTuongResponse>>("api/DoiTuong");
            return list ?? new List<DoiTuongResponse>();
        }
        catch
        {
            return new List<DoiTuongResponse>();
        }
    }

    // ======================
    // GET BY ID
    // ======================
    public async Task<DoiTuongResponse?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<DoiTuongResponse?>($"api/DoiTuong/{id}");
        }
        catch
        {
            return null;
        }
    }

    // ======================
    // CREATE
    // ======================
    public async Task<(bool Success, string Message)> CreateAsync(DoiTuongRequest req)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/DoiTuong", req);
            var message = await res.Content.ReadAsStringAsync();
            return (res.IsSuccessStatusCode, message);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    // ======================
    // UPDATE
    // ======================
    public async Task<(bool Success, string Message)> UpdateAsync(int id, DoiTuongRequest req)
    {
        try
        {
            var res = await _http.PutAsJsonAsync($"api/DoiTuong/{id}", req);
            var message = await res.Content.ReadAsStringAsync();
            return (res.IsSuccessStatusCode, message);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    // ======================
    // DELETE
    // ======================
    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var res = await _http.DeleteAsync($"api/DoiTuong/{id}");
            return res.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}

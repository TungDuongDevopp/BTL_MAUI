using NganSach.Core.DTOs.PhieuThuChi;

namespace NganSach.UI.Services;

using System.Net.Http.Json;

public class ReceiptApiService
{
    private readonly HttpClient _http;

    public ReceiptApiService()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("http://192.168.1.2:5020/")
        };
    }

    // ======================
    // GET ALL
    // ======================
    public async Task<List<PhieuThuChiResponse>> GetAllAsync()
    {
        try
        {
            var list = await _http.GetFromJsonAsync<List<PhieuThuChiResponse>>("api/PhieuThuChi");
            return list ?? new List<PhieuThuChiResponse>();
        }
        catch
        {
            return new List<PhieuThuChiResponse>();
        }
    }

    // ======================
    // GET BY ID
    // ======================
    public async Task<PhieuThuChiResponse?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<PhieuThuChiResponse?>($"api/PhieuThuChi/{id}");
        }
        catch
        {
            return null;
        }
    }

    // ======================
    // CREATE
    // ======================
    public async Task<(bool Success, string Message)> CreateAsync(PhieuThuChiRequest req)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/PhieuThuChi", req);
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
    public async Task<(bool Success, string Message)> UpdateAsync(int id, PhieuThuChiRequest req)
    {
        try
        {
            var res = await _http.PutAsJsonAsync($"api/PhieuThuChi/{id}", req);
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
    public async Task<(bool Success, string Message)> DeleteAsync(int id)
    {
        try
        {
            var res = await _http.DeleteAsync($"api/PhieuThuChi/{id}");
            var message = await res.Content.ReadAsStringAsync();
            return (res.IsSuccessStatusCode, message);
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }
}


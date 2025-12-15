using NganSach.Core.DTOs.NguoiDung;
using System.Net.Http.Json;

namespace NganSach.UI.Services;

public class NguoiDungApiService
{
    private readonly HttpClient _http;

    public NguoiDungApiService()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("http://192.168.1.2:5020/")
        };
    }

    // ======================
    // GET ALL
    // ======================
    public async Task<List<NguoiDungResponse>> GetAllAsync()
    {
        try
        {
            var users = await _http.GetFromJsonAsync<List<NguoiDungResponse>>("api/NguoiDung");
            return users ?? new List<NguoiDungResponse>();
        }
        catch
        {
            return new List<NguoiDungResponse>();
        }
    }

    // ======================
    // GET BY ID
    // ======================
    public async Task<NguoiDungResponse?> GetByIdAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<NguoiDungResponse?>($"api/NguoiDung/{id}");
        }
        catch
        {
            return null;
        }
    }

    // ======================
    // CREATE
    // ======================
    public async Task<(bool Success, string Message)> CreateAsync(NguoiDungRequest req)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/NguoiDung", req);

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
    public async Task<(bool Success, string Message)> UpdateAsync(int id, NguoiDungUpdateRequest req)
    {
        try
        {
            var res = await _http.PutAsJsonAsync($"api/NguoiDung/{id}", req);
            return (res.IsSuccessStatusCode, await res.Content.ReadAsStringAsync());
        }
        catch (Exception ex)
        {
            return (false, ex.Message);
        }
    }

    // ======================
    // CHANGE PASSWORD
    // ======================
    public async Task<bool> ChangePasswordAsync(int id, ChangePasswordRequest req)
    {
        try
        {
            var res = await _http.PutAsJsonAsync($"api/NguoiDung/{id}/doimatkhau", req);
            return res.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    // ======================
    // SET STATUS
    // ======================
    public async Task<bool> SetStatusAsync(int id, SetStatusRequest req)
    {
        try
        {
            var res = await _http.PutAsJsonAsync($"api/NguoiDung/{id}/trangthai", req);
            return res.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    // ======================
    // DELETE
    // ======================
    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var res = await _http.DeleteAsync($"api/NguoiDung/{id}");
            return res.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}

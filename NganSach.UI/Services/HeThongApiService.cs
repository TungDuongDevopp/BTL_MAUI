using NganSach.Core.DTOs.HeThong;
using System.Net.Http.Json;

namespace NganSach.UI.Services;

public class HeThongApiService
{
    private readonly HttpClient _http;

    public HeThongApiService()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("http://192.168.1.2:5020/")
        };
    }

    public async Task<List<HeThongResponse>> GetAllAsync()
    {
        var response = await _http.GetAsync("api/HeThong");

        if (!response.IsSuccessStatusCode)
            return new List<HeThongResponse>();

        var data = await response.Content.ReadFromJsonAsync<List<HeThongResponse>>();
        return data ?? new List<HeThongResponse>();
    }
}
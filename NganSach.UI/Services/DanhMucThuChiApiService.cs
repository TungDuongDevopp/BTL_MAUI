using NganSach.Core.DTOs.DanhMucThuChi;
using System.Net.Http.Json;
using System.Text.Json;

public class DanhMucThuChiApiService
{
    private readonly HttpClient _http;

    public DanhMucThuChiApiService()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("http://192.168.1.2:5020/")
        };
    }

    private JsonSerializerOptions _options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    // GET ALL
    public async Task<List<DanhMucThuChiResponse>> GetAll()
    {
        var res = await _http.GetFromJsonAsync<List<DanhMucThuChiResponse>>(
            "api/DanhMucThuChi", _options);

        return res ?? new List<DanhMucThuChiResponse>();
    }

    // GET BY ID
    public async Task<DanhMucThuChiResponse?> GetById(int id)
    {
        return await _http.GetFromJsonAsync<DanhMucThuChiResponse?>(
            $"api/DanhMucThuChi/{id}", _options);
    }

    // CREATE
    public async Task<bool> Create(DanhMucThuChiRequest req)
    {
        var res = await _http.PostAsJsonAsync("api/DanhMucThuChi", req);
        return res.IsSuccessStatusCode;
    }

    // UPDATE
    public async Task<bool> Update(int id, DanhMucThuChiRequest req)
    {
        var res = await _http.PutAsJsonAsync($"api/DanhMucThuChi/{id}", req);
        return res.IsSuccessStatusCode;
    }

    // DELETE
    public async Task<bool> Delete(int id)
    {
        var res = await _http.DeleteAsync($"api/DanhMucThuChi/{id}");
        return res.IsSuccessStatusCode;
    }
}

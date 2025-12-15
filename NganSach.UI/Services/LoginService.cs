using NganSach.Core.DTOs.Auth;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace NganSach.UI.Services;

public class LoginService
{
    private readonly HttpClient _httpClient;

    public LoginService()
    {
        var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback =
            (sender, cert, chain, sslPolicyErrors) => true;

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://192.168.1.2:5020/")
        };
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/Auth/login", request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine("LOGIN FAIL: " + error);
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<AuthResponse>();

            return result;
        }
        catch (HttpRequestException ex)
        {
            System.Diagnostics.Debug.WriteLine("HTTP ERROR: " + ex.Message);
            return null;
        }
        catch (TaskCanceledException ex)
        {
            System.Diagnostics.Debug.WriteLine("TIMEOUT: " + ex.Message);
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("UNKNOWN ERROR: " + ex);
            return null;
        }
    }


    // OVERLOAD: Cho phép gọi LoginAsync(username, password)
    public Task<AuthResponse?> LoginAsync(string username, string password)
    {
        var req = new LoginRequest
        {
            Username = username,
            Password = password
        };

        return LoginAsync(req);
    }

}

using SistemaClinica.MVC.Models;
using System.Net.Http.Json;

namespace SistemaClinica.MVC.Services;

public class AuthService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AuthService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<LoginResponse?> LoginAsync(
        LoginViewModel model)
    {
        var client = _httpClientFactory
            .CreateClient("SistemaClinicaAPI");

        var response = await client.PostAsJsonAsync(
            "api/Auth/login",
            model);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<LoginResponse>();
    }
}
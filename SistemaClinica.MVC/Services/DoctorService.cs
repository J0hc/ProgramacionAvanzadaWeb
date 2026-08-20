using SistemaClinica.MVC.Models.Doctors;
using System.Net;
using System.Net.Http.Json;

namespace SistemaClinica.MVC.Services;

public class DoctorService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DoctorService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private HttpClient GetClient()
    {
        return _httpClientFactory
            .CreateClient("SistemaClinicaAPI");
    }

    // ========================================
    // GET ALL
    // ========================================

    public async Task<List<DoctorViewModel>> GetAllAsync()
    {
        var client = GetClient();

        var response = await client.GetAsync("api/Doctors");

        if (!response.IsSuccessStatusCode)
        {
            return new List<DoctorViewModel>();
        }

        var doctors = await response.Content
            .ReadFromJsonAsync<List<DoctorViewModel>>();

        return doctors ?? new List<DoctorViewModel>();
    }

    // ========================================
    // GET BY ID
    // ========================================

    public async Task<DoctorViewModel?> GetByIdAsync(int id)
    {
        var client = GetClient();

        var response = await client.GetAsync(
            $"api/Doctors/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<DoctorViewModel>();
    }

    // ========================================
    // CREATE
    // ========================================

    public async Task<(bool Success, string? Error)>
        CreateAsync(CreateDoctorViewModel model)
    {
        var client = GetClient();

        var response = await client.PostAsJsonAsync(
            "api/Doctors",
            model);

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var error = await GetErrorMessageAsync(response);

        return (false, error);
    }

    // ========================================
    // UPDATE
    // ========================================

    public async Task<(bool Success, string? Error)>
        UpdateAsync(
            int id,
            UpdateDoctorViewModel model)
    {
        var client = GetClient();

        var response = await client.PutAsJsonAsync(
            $"api/Doctors/{id}",
            model);

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var error = await GetErrorMessageAsync(response);

        return (false, error);
    }

    // ========================================
    // DELETE
    // ========================================

    public async Task<(bool Success, string? Error)>
        DeleteAsync(int id)
    {
        var client = GetClient();

        var response = await client.DeleteAsync(
            $"api/Doctors/{id}");

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var error = await GetErrorMessageAsync(response);

        return (false, error);
    }

    // ========================================
    // ERROR
    // ========================================

    private async Task<string> GetErrorMessageAsync(
        HttpResponseMessage response)
    {
        try
        {
            var error = await response.Content
                .ReadFromJsonAsync<ApiError>();

            if (!string.IsNullOrWhiteSpace(error?.Message))
            {
                return error.Message;
            }
        }
        catch
        {
        }

        return $"Error al comunicarse con la API. Código: {(int)response.StatusCode}";
    }

    private class ApiError
    {
        public string? Message { get; set; }
    }
}
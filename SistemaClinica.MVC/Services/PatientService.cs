using SistemaClinica.MVC.Models.Patient;
using System.Net;
using System.Net.Http.Json;

namespace SistemaClinica.MVC.Services;
public class PatientService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public PatientService(IHttpClientFactory httpClientFactory)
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

    public async Task<List<PatientViewModel>> GetAllAsync()
    {
        var client = GetClient();

        var response = await client.GetAsync("api/Patients");

        if (!response.IsSuccessStatusCode)
        {
            return new List<PatientViewModel>();
        }

        var patients = await response.Content
            .ReadFromJsonAsync<List<PatientViewModel>>();

        return patients ?? new List<PatientViewModel>();
    }

    // ========================================
    // GET BY ID
    // ========================================

    public async Task<PatientViewModel?> GetByIdAsync(int id)
    {
        var client = GetClient();

        var response = await client.GetAsync(
            $"api/Patients/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<PatientViewModel>();
    }

    // ========================================
    // CREATE
    // ========================================

    public async Task<(bool Success, string? Error)>
        CreateAsync(CreatePatientViewModel model)
    {
        var client = GetClient();

        var response = await client.PostAsJsonAsync(
            "api/Patients",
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
            UpdatePatientViewModel model)
    {
        var client = GetClient();

        var response = await client.PutAsJsonAsync(
            $"api/Patients/{id}",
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
            $"api/Patients/{id}");

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        var error = await GetErrorMessageAsync(response);

        return (false, error);
    }

    // ========================================
    // ERROR MESSAGE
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
            // Ignoramos errores de lectura
        }

        return $"Error al comunicarse con la API. Código: {(int)response.StatusCode}";
    }

    private class ApiError
    {
        public string? Message { get; set; }
    }
}
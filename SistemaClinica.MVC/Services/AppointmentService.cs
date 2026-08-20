using SistemaClinica.MVC.Models.Appointments;
using System.Net;
using System.Net.Http.Json;

namespace SistemaClinica.MVC.Services;

public class AppointmentService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AppointmentService(
        IHttpClientFactory httpClientFactory)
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

    public async Task<List<AppointmentViewModel>> GetAllAsync()
    {
        var client = GetClient();

        var response = await client.GetAsync(
            "api/Appointments");

        if (!response.IsSuccessStatusCode)
        {
            return new List<AppointmentViewModel>();
        }

        var appointments = await response.Content
            .ReadFromJsonAsync<List<AppointmentViewModel>>();

        return appointments
            ?? new List<AppointmentViewModel>();
    }

    // ========================================
    // GET BY ID
    // ========================================

    public async Task<AppointmentViewModel?> GetByIdAsync(
        int id)
    {
        var client = GetClient();

        var response = await client.GetAsync(
            $"api/Appointments/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content
            .ReadFromJsonAsync<AppointmentViewModel>();
    }

    // ========================================
    // CREATE
    // ========================================

    public async Task<(bool Success, string? Error)>
        CreateAsync(CreateAppointmentViewModel model)
    {
        var client = GetClient();

        var response = await client.PostAsJsonAsync(
            "api/Appointments",
            new
            {
                model.PatientId,
                model.DoctorId,
                model.AppointmentDate
            });

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        return (false, await GetErrorMessageAsync(response));
    }

    // ========================================
    // UPDATE
    // ========================================

    public async Task<(bool Success, string? Error)>
        UpdateAsync(
            int id,
            UpdateAppointmentViewModel model)
    {
        var client = GetClient();

        var response = await client.PutAsJsonAsync(
            $"api/Appointments/{id}",
            new
            {
                model.PatientId,
                model.DoctorId,
                model.AppointmentDate
            });

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        return (false, await GetErrorMessageAsync(response));
    }

    // ========================================
    // DELETE
    // ========================================

    public async Task<(bool Success, string? Error)>
        DeleteAsync(int id)
    {
        var client = GetClient();

        var response = await client.DeleteAsync(
            $"api/Appointments/{id}");

        if (response.IsSuccessStatusCode)
        {
            return (true, null);
        }

        return (false, await GetErrorMessageAsync(response));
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
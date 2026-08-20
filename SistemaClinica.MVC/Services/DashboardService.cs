namespace SistemaClinica.MVC.Services;
using System.Text.Json;

public class DashboardService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DashboardService(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<int> GetPatientsCountAsync()
    {
        return await GetCountAsync("api/Patients");
    }

    public async Task<int> GetDoctorsCountAsync()
    {
        return await GetCountAsync("api/Doctors");
    }

    public async Task<int> GetAppointmentsCountAsync()
    {
        return await GetCountAsync("api/Appointments");
    }

    private async Task<int> GetCountAsync(string endpoint)
    {
        var client = _httpClientFactory
            .CreateClient("SistemaClinicaAPI");

        var response = await client.GetAsync(endpoint);

        if (!response.IsSuccessStatusCode)
        {
            return 0;
        }

        var json = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(json))
        {
            return 0;
        }

        try
        {
            var data = JsonSerializer.Deserialize<JsonElement>(json);

            if (data.ValueKind == JsonValueKind.Array)
            {
                return data.GetArrayLength();
            }
        }
        catch
        {
            return 0;
        }

        return 0;
    }
}
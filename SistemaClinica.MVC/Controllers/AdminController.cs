using SistemaClinica.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaClinica.MVC.Services;

namespace Frontend.MVC.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminController : Controller
{
    private readonly DashboardService _dashboardService;

    public AdminController(
        DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var model = new Dashboard
        {
            TotalPatients =
                await _dashboardService.GetPatientsCountAsync(),

            TotalDoctors =
                await _dashboardService.GetDoctorsCountAsync(),

            TotalAppointments =
                await _dashboardService.GetAppointmentsCountAsync(),

            UserName =
                User.Identity?.Name ?? string.Empty,

            Email =
                User.FindFirst(
                    System.Security.Claims.ClaimTypes.Email
                )?.Value ?? string.Empty,

            Role =
                User.FindFirst(
                    System.Security.Claims.ClaimTypes.Role
                )?.Value ?? string.Empty
        };

        return View(model);
    }
}
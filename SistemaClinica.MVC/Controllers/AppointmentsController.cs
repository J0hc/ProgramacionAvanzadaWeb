using SistemaClinica.MVC.Models.Appointments;
using SistemaClinica.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaClinica.MVC.Models.Appointments;
using SistemaClinica.MVC.Services;

namespace Frontend.MVC.Controllers;

[Authorize(Roles = "Administrador")]
public class AppointmentsController : Controller
{
    private readonly AppointmentService _appointmentService;
    private readonly PatientService _patientService;
    private readonly DoctorService _doctorService;

    public AppointmentsController(
        AppointmentService appointmentService,
        PatientService patientService,
        DoctorService doctorService)
    {
        _appointmentService = appointmentService;
        _patientService = patientService;
        _doctorService = doctorService;
    }

    // ========================================
    // INDEX
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var appointments =
            await _appointmentService.GetAllAsync();

        return View(appointments);
    }

    // ========================================
    // DETAILS
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var appointment =
            await _appointmentService.GetByIdAsync(id);

        if (appointment == null)
        {
            return NotFound();
        }

        return View(appointment);
    }

    // ========================================
    // CREATE - GET
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateAppointmentViewModel();

        await LoadListsAsync(model);

        return View(model);
    }

    // ========================================
    // CREATE - POST
    // ========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateAppointmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadListsAsync(model);

            return View(model);
        }

        var result =
            await _appointmentService.CreateAsync(model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error
                ?? "No se pudo crear la cita.");

            await LoadListsAsync(model);

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Cita creada correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // ========================================
    // EDIT - GET
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var appointment =
            await _appointmentService.GetByIdAsync(id);

        if (appointment == null)
        {
            return NotFound();
        }

        var model = new UpdateAppointmentViewModel
        {
            Id = appointment.Id,
            PatientId = appointment.PatientId,
            DoctorId = appointment.DoctorId,
            AppointmentDate = appointment.AppointmentDate
        };

        await LoadListsAsync(model);

        return View(model);
    }

    // ========================================
    // EDIT - POST
    // ========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UpdateAppointmentViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await LoadListsAsync(model);

            return View(model);
        }

        var result =
            await _appointmentService.UpdateAsync(
                id,
                model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error
                ?? "No se pudo actualizar la cita.");

            await LoadListsAsync(model);

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Cita actualizada correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // ========================================
    // DELETE - GET
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var appointment =
            await _appointmentService.GetByIdAsync(id);

        if (appointment == null)
        {
            return NotFound();
        }

        return View(appointment);
    }

    // ========================================
    // DELETE - POST
    // ========================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id)
    {
        var result =
            await _appointmentService.DeleteAsync(id);

        if (!result.Success)
        {
            TempData["ErrorMessage"] =
                result.Error
                ?? "No se pudo eliminar la cita.";

            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] =
            "Cita eliminada correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // ========================================
    // CARGAR PACIENTES Y DOCTORES
    // ========================================

    private async Task LoadListsAsync(
        CreateAppointmentViewModel model)
    {
        var patients =
            await _patientService.GetAllAsync();

        var doctors =
            await _doctorService.GetAllAsync();

        model.Patients = patients.Select(p =>
            new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Name} - {p.Identification}"
            });

        model.Doctors = doctors.Select(d =>
            new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"{d.Name} - {d.Specialty}"
            });
    }

    private async Task LoadListsAsync(
        UpdateAppointmentViewModel model)
    {
        var patients =
            await _patientService.GetAllAsync();

        var doctors =
            await _doctorService.GetAllAsync();

        model.Patients = patients.Select(p =>
            new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.Name} - {p.Identification}"
            });

        model.Doctors = doctors.Select(d =>
            new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = $"{d.Name} - {d.Specialty}"
            });
    }
}
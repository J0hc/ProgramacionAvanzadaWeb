
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaClinica.MVC.Services;

namespace SistemaClinica.MVC.Controllers;

[Authorize(Roles = "Administrador")]
public class ReportsController : Controller
{
    private readonly PatientService _patientService;
    private readonly DoctorService _doctorService;
    private readonly AppointmentService _appointmentService;
    private readonly PdfService _pdfService;

    public ReportsController(
        PatientService patientService,
        DoctorService doctorService,
        AppointmentService appointmentService,
        PdfService pdfService)
    {
        _patientService = patientService;
        _doctorService = doctorService;
        _appointmentService = appointmentService;
        _pdfService = pdfService;
    }

    // ========================================
    // PACIENTES
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Patients()
    {
        var patients =
            await _patientService.GetAllAsync();

        var pdf =
            _pdfService.GeneratePatientsPdf(patients);

        return File(
            pdf,
            "application/pdf",
            $"Pacientes-{DateTime.Now:yyyyMMdd-HHmmss}.pdf");
    }

    // ========================================
    // DOCTORES
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Doctors()
    {
        var doctors =
            await _doctorService.GetAllAsync();

        var pdf =
            _pdfService.GenerateDoctorsPdf(doctors);

        return File(
            pdf,
            "application/pdf",
            $"Doctores-{DateTime.Now:yyyyMMdd-HHmmss}.pdf");
    }

    // ========================================
    // CITAS
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Appointments()
    {
        var appointments =
            await _appointmentService.GetAllAsync();

        var pdf =
            _pdfService.GenerateAppointmentsPdf(
                appointments);

        return File(
            pdf,
            "application/pdf",
            $"Citas-{DateTime.Now:yyyyMMdd-HHmmss}.pdf");
    }
}
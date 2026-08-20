using SistemaClinica.MVC.Models.Patient;
using SistemaClinica.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaClinica.MVC.Controllers;


namespace SistemaClinica.MVC.Controllers;

[Authorize(Roles = "Administrador")]
public class PatientController : Controller
{
    private readonly PatientService _patientService;

    public PatientController(PatientService patientService)
    {
        _patientService = patientService;
    }

    // ========================================
    // GET: /Patients
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var patients = await _patientService.GetAllAsync();

        return View(patients);
    }

    // ========================================
    // GET: /Patients/Details/5
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var patient = await _patientService.GetByIdAsync(id);

        if (patient == null)
        {
            return NotFound();
        }

        return View(patient);
    }

    // ========================================
    // GET: /Patients/Create
    // ========================================

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // ========================================
    // POST: /Patients/Create
    // ========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreatePatientViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _patientService.CreateAsync(model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error ?? "No se pudo crear el paciente.");

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Paciente creado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // ========================================
    // GET: /Patients/Edit/5
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var patient = await _patientService.GetByIdAsync(id);

        if (patient == null)
        {
            return NotFound();
        }

        var model = new UpdatePatientViewModel
        {
            Id = patient.Id,
            Name = patient.Name,
            Identification = patient.Identification,
            Phone = patient.Phone,
            Email = patient.Email
        };

        return View(model);
    }

    // ========================================
    // POST: /Patients/Edit/5
    // ========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UpdatePatientViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _patientService.UpdateAsync(
            id,
            model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error ?? "No se pudo actualizar el paciente.");

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Paciente actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // ========================================
    // GET: /Patients/Delete/5
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await _patientService.GetByIdAsync(id);

        if (patient == null)
        {
            return NotFound();
        }

        return View(patient);
    }

    // ========================================
    // POST: /Patients/Delete/5
    // ========================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id)
    {
        var result = await _patientService.DeleteAsync(id);

        if (!result.Success)
        {
            TempData["ErrorMessage"] =
                result.Error ?? "No se pudo eliminar el paciente.";

            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] =
            "Paciente eliminado correctamente.";

        return RedirectToAction(nameof(Index));
    }
}
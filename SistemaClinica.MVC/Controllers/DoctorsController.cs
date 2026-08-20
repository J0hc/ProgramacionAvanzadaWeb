
using SistemaClinica.MVC.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaClinica.MVC.Models.Doctors;

namespace SistemaClinica.MVC.Controllers;

[Authorize(Roles = "Administrador")]
public class DoctorsController : Controller
{
    private readonly DoctorService _doctorService;

    public DoctorsController(DoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    // ========================================
    // GET: /Doctors
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var doctors = await _doctorService.GetAllAsync();

        return View(doctors);
    }

    // ========================================
    // GET: /Doctors/Details/5
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var doctor = await _doctorService.GetByIdAsync(id);

        if (doctor == null)
        {
            return NotFound();
        }

        return View(doctor);
    }

    // ========================================
    // GET: /Doctors/Create
    // ========================================

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // ========================================
    // POST: /Doctors/Create
    // ========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateDoctorViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _doctorService.CreateAsync(model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error ?? "No se pudo crear el doctor.");

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Doctor creado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // ========================================
    // GET: /Doctors/Edit/5
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await _doctorService.GetByIdAsync(id);

        if (doctor == null)
        {
            return NotFound();
        }

        var model = new UpdateDoctorViewModel
        {
            Id = doctor.Id,
            Name = doctor.Name,
            Specialty = doctor.Specialty
        };

        return View(model);
    }

    // ========================================
    // POST: /Doctors/Edit/5
    // ========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        UpdateDoctorViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _doctorService.UpdateAsync(
            id,
            model);

        if (!result.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error ?? "No se pudo actualizar el doctor.");

            return View(model);
        }

        TempData["SuccessMessage"] =
            "Doctor actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // ========================================
    // GET: /Doctors/Delete/5
    // ========================================

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await _doctorService.GetByIdAsync(id);

        if (doctor == null)
        {
            return NotFound();
        }

        return View(doctor);
    }

    // ========================================
    // POST: /Doctors/Delete/5
    // ========================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        int id)
    {
        var result = await _doctorService.DeleteAsync(id);

        if (!result.Success)
        {
            TempData["ErrorMessage"] =
                result.Error ?? "No se pudo eliminar el doctor.";

            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] =
            "Doctor eliminado correctamente.";

        return RedirectToAction(nameof(Index));
    }
}
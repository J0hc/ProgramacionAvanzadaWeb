using SistemaClinica.MVC.Models;
using SistemaClinica.MVC.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Frontend.MVC.Controllers;

public class AccountController : Controller
{
    private readonly AuthService _authService;

    public AccountController(AuthService authService)
    {
        _authService = authService;
    }

    // ========================================
    // GET: /Account/Login
    // ========================================

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(
                "Dashboard",
                "Admin");
        }

        return View();
    }

    // ========================================
    // POST: /Account/Login
    // ========================================

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.LoginAsync(model);

        if (result == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Correo o contraseña incorrectos.");

            return View(model);
        }

        // ========================================
        // CREAR CLAIMS
        // ========================================

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.Name,
                result.Email),

            new Claim(
                ClaimTypes.Email,
                result.Email),

            new Claim(
                ClaimTypes.Role,
                result.Role),

            new Claim(
                "AccessToken",
                result.Token)
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        // ========================================
        // CREAR COOKIE
        // ========================================

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = result.Expiration
            });

        return RedirectToAction(
            "Dashboard",
            "Admin");
    }

    // ========================================
    // LOGOUT
    // ========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login");
    }

    // ========================================
    // ACCESS DENIED
    // ========================================

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;

namespace Backend.Infrastructure.Identity;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        const string roleName = "Administrador";

        const string adminEmail = "admin@sistemaclinica.com";
        const string adminPassword = "Admin123*";

        // ==========================================
        // 1. CREAR ROL ADMINISTRADOR
        // ==========================================

        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var role = new IdentityRole(roleName);

            var roleResult = await roleManager.CreateAsync(role);

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    "No se pudo crear el rol Administrador: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }

        // ==========================================
        // 2. BUSCAR USUARIO ADMINISTRADOR
        // ==========================================

        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        // ==========================================
        // 3. CREAR USUARIO ADMINISTRADOR
        // ==========================================

        if (adminUser == null)
        {
            adminUser = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            var userResult = await userManager.CreateAsync(
                adminUser,
                adminPassword);

            if (!userResult.Succeeded)
            {
                throw new Exception(
                    "No se pudo crear el usuario Administrador: " +
                    string.Join(", ", userResult.Errors.Select(e => e.Description)));
            }
        }

        // ==========================================
        // 4. ASIGNAR ROL ADMINISTRADOR
        // ==========================================

        if (!await userManager.IsInRoleAsync(adminUser, roleName))
        {
            var roleResult = await userManager.AddToRoleAsync(
                adminUser,
                roleName);

            if (!roleResult.Succeeded)
            {
                throw new Exception(
                    "No se pudo asignar el rol Administrador: " +
                    string.Join(", ", roleResult.Errors.Select(e => e.Description)));
            }
        }
    }
}
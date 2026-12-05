using Bistro.Web.Data;
using Bistro.Web.Models.Entities;
using Bistro.Web.Security;
using Microsoft.EntityFrameworkCore;
using System.Text;
namespace Bistro.Web.Services;
public static class AdminInitializer
{
    public static async Task RunAsync(BistroDbContext db)
    {
        var rol = await db.Roles.SingleOrDefaultAsync(r => r.Nombre == "Administrador" && r.Activo);
        if (rol is null) { Console.WriteLine("No existe un rol Administrador activo."); return; }
        if (await db.Usuarios.AnyAsync(u => u.Rols.Any(r => r.Id == rol.Id)))
        { Console.WriteLine("Ya existe una cuenta administradora. No se realizaron cambios."); return; }
        if (await db.Usuarios.AnyAsync(u => u.NombreUsuario == "admin"))
        { Console.WriteLine("El usuario admin ya existe. No se realizaron cambios."); return; }
        if (Console.IsInputRedirected) { Console.WriteLine("Ejecuta el comando en una terminal interactiva."); return; }
        Console.Write("Contraseña para admin (12 a 128 caracteres): ");
        string password = ReadPassword();
        Console.Write("Confirma la contraseña: ");
        string confirmation = ReadPassword();
        if (password.Length < 12 || password.Length > 128 || string.IsNullOrWhiteSpace(password) || password != confirmation)
        { Console.WriteLine("Contraseña inválida o las contraseñas no coinciden."); return; }
        var (hash, salt, iterations) = PasswordService.Crear(password);
        var user = new Usuario { Nombre = "Carlos Sánchez", NombreUsuario = "admin", Activo = true,
            PasswordHash = hash, PasswordSalt = salt, PasswordIteraciones = iterations };
        user.Rols.Add(rol);
        db.Usuarios.Add(user);
        await db.SaveChangesAsync();
        Console.WriteLine("Administrador creado correctamente. Usuario: admin");
    }
    private static string ReadPassword()
    {
        var value = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return value.ToString(); }
            if (key.Key == ConsoleKey.Backspace) { if (value.Length > 0) value.Length--; }
            else if (!char.IsControl(key.KeyChar)) value.Append(key.KeyChar);
        }
    }
}

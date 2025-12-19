using Gasolinera_Guayagas.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Gasolinera_Guayagas.Services
{
    public static class AuthService
    {
        public static bool Login(string usuarioTxt, string passwordTxt, out Usuario? usuario)
        {
            usuario = null;

            using var db = new DatabaseContext();
            string hash = SeguridadService.CalcularSHA256(passwordTxt);

            usuario = db.Usuarios
                .Include(u => u.Empleado) // ✅ CARGA COMPLETA
                .FirstOrDefault(u =>
                    u.NombreUsuario == usuarioTxt &&
                    u.PasswordHash == hash &&
                    u.Activo);

            if (usuario == null)
                return false;

            SesionActual.IniciarSesion(usuario);
            return true;
        }
    }
}

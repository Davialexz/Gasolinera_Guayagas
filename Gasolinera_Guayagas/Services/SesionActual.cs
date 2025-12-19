using Gasolinera_Guayagas.Models;

namespace Gasolinera_Guayagas.Services
{
    public static class SesionActual
    {
        public static Usuario? Usuario { get; private set; }
        public static Empleado? Empleado { get; private set; }

        public static bool Autenticado => Usuario != null;

        public static void IniciarSesion(Usuario usuario)
        {
            Usuario = usuario;
            Empleado = usuario.Empleado;
        }

        public static void CerrarSesion()
        {
            Usuario = null;
            Empleado = null;
        }
    }
}

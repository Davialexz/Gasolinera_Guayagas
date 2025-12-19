using System.Linq;
using Gasolinera_Guayagas.Models;

namespace Gasolinera_Guayagas.Services
{
    public static class EmpleadoService
    {
        public static Empleado? ObtenerPorCedula(string cedula)
        {
            using var db = new DatabaseContext();

            return db.Empleados
                .FirstOrDefault(e => e.Cedula == cedula && e.Activo);
        }
    }
}

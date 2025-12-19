using System;
using System.Collections.Generic;

namespace Gasolinera_Guayagas.Models
{
    public class Empleado
    {
        public int EmpleadoId { get; set; }
        public string Cedula { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Celular { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public bool TieneDiscapacidad { get; set; }
        public bool Activo { get; set; } = true;

        public Usuario? Usuario { get; set; }
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}

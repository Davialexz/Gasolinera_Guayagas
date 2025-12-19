using System;
using System.Collections.Generic;

namespace Gasolinera_Guayagas.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }

        public string Cedula { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;

        public string Celular { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;

        public TipoVehiculo TipoVehiculo { get; set; }

        // ✅ PROPIEDAD QUE FALTABA
        public bool Activo { get; set; } = true;

        // ===================== RELACIONES =====================
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}

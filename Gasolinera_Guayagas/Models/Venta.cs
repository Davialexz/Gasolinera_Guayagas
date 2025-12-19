using System;
using System.Collections.Generic;

namespace Gasolinera_Guayagas.Models
{
    public class Venta
    {
        public int VentaId { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        public int EmpleadoId { get; set; }
        public Empleado Empleado { get; set; } = null!;

        public int CombustibleId { get; set; }
        public Combustible Combustible { get; set; } = null!;

        public decimal Galones { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaVenta { get; set; }

        // ✅ ÚNICA RELACIÓN VÁLIDA
        public ICollection<VentaProductoAdicional> VentaProductosAdicionales { get; set; }
            = new List<VentaProductoAdicional>();
    }
}

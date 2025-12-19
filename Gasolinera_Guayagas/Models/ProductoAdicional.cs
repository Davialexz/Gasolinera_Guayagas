using System.Collections.Generic;

namespace Gasolinera_Guayagas.Models
{
    public class ProductoAdicional
    {
        public int ProductoAdicionalId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public decimal Precio { get; set; }

        public bool Activo { get; set; } = true;

        // ✅ RELACIÓN CORRECTA Y ÚNICA
        public ICollection<VentaProducto> VentaProductos { get; set; }
            = new List<VentaProducto>();
    }
}

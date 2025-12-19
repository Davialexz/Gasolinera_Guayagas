using System;

namespace Gasolinera_Guayagas.Models
{
    public class VentaProducto
    {
        public int VentaProductoId { get; set; }

        public int VentaId { get; set; }
        public Venta Venta { get; set; } = null!;

        public int ProductoAdicionalId { get; set; }
        public ProductoAdicional ProductoAdicional { get; set; } = null!;

        public decimal Precio { get; set; }
    }
}

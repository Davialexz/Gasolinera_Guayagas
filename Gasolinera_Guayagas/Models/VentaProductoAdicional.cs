using System;

namespace Gasolinera_Guayagas.Models
{
    public class VentaProductoAdicional
    {
        public int VentaProductoAdicionalId { get; set; }

        public int VentaId { get; set; }
        public Venta Venta { get; set; } = null!;

        public int ProductoAdicionalId { get; set; }
        public ProductoAdicional ProductoAdicional { get; set; } = null!;

        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}

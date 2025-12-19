using System.Collections.Generic;

namespace Gasolinera_Guayagas.Models
{
    public class Combustible
    {
        public int CombustibleId { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public decimal PrecioGalon { get; set; }
        public decimal ExistenciaGalones { get; set; }
        public bool Activo { get; set; } = true;

        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}

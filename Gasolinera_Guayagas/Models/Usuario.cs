namespace Gasolinera_Guayagas.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        // ⬅️ SIEMPRE HASH
        public string PasswordHash { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public int EmpleadoId { get; set; }
        public Empleado Empleado { get; set; } = null!;
    }
}

using System.Security.Cryptography;
using System.Text;

namespace Gasolinera_Guayagas.Services
{
    public static class SeguridadService
    {
        public static string CalcularSHA256(string texto)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));

            var sb = new StringBuilder();
            foreach (var b in bytes)
                sb.Append(b.ToString("x2"));

            return sb.ToString();
        }
    }
}

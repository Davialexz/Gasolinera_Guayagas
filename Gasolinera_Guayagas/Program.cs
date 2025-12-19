using Gasolinera_Guayagas.Forms;
using System;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Crear base de datos si no existe
                using (var db = new DatabaseContext())
                {
                    db.Database.EnsureCreated();

                    // Verificar si hay datos básicos
                    if (!db.Combustibles.Any())
                    {
                        // Agregar combustibles por defecto
                        db.Combustibles.Add(new Models.Combustible
                        {
                            Tipo = "Extra",
                            PrecioGalon = 2.50m,
                            ExistenciaGalones = 1000,
                            Activo = true
                        });
                        db.Combustibles.Add(new Models.Combustible
                        {
                            Tipo = "Super",
                            PrecioGalon = 2.80m,
                            ExistenciaGalones = 1000,
                            Activo = true
                        });
                        db.Combustibles.Add(new Models.Combustible
                        {
                            Tipo = "Diésel",
                            PrecioGalon = 1.80m,
                            ExistenciaGalones = 1000,
                            Activo = true
                        });
                    }

                    if (!db.ProductosAdicionales.Any())
                    {
                        // Agregar productos adicionales por defecto
                        db.ProductosAdicionales.Add(new Models.ProductoAdicional
                        {
                            Nombre = "Aceite Motor",
                            Precio = 25.00m,
                            Activo = true
                        });
                        db.ProductosAdicionales.Add(new Models.ProductoAdicional
                        {
                            Nombre = "Limpiavidrios",
                            Precio = 3.50m,
                            Activo = true
                        });
                        db.ProductosAdicionales.Add(new Models.ProductoAdicional
                        {
                            Nombre = "Agua Mineral",
                            Precio = 1.00m,
                            Activo = true
                        });
                    }

                    db.SaveChanges();
                }

                Application.Run(new frmLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar la aplicación:\n{ex.Message}",
                    "Error de Inicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
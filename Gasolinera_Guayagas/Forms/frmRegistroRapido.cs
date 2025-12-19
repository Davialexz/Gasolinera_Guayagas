using System;
using System.Windows.Forms;
using Gasolinera_Guayagas.Models;
using Gasolinera_Guayagas.Services;

namespace Gasolinera_Guayagas.Forms
{
    public partial class frmRegistroRapido : Form
    {
        public frmRegistroRapido()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            using var db = new DatabaseContext();

            Empleado empleado = new Empleado
            {
                Cedula = txtCedula.Text,
                Nombres = txtNombres.Text,
                Apellidos = txtApellidos.Text,
                Activo = true
            };

            db.Empleados.Add(empleado);
            db.SaveChanges();

            Usuario usuario = new Usuario
            {
                NombreUsuario = txtUsuario.Text,
                PasswordHash = SeguridadService.CalcularSHA256(txtPassword.Text),
                EmpleadoId = empleado.EmpleadoId,
                Activo = true
            };

            db.Usuarios.Add(usuario);
            db.SaveChanges();

            MessageBox.Show(
                "Usuario registrado correctamente",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            Close();
        }
    }
}

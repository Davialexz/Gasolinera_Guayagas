using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Gasolinera_Guayagas.Models;
using Gasolinera_Guayagas.Services;

namespace Gasolinera_Guayagas
{
    public partial class frmLoginVenta : Form
    {
        private readonly DatabaseContext db = new();

        public frmLoginVenta()
        {
            InitializeComponent();
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                MessageBox.Show("Ingrese usuario y contraseña");
                return;
            }

            string hash = SeguridadService.CalcularSHA256(txtContraseña.Text);

            var usuario = db.Usuarios
                .Include(u => u.Empleado)
                .FirstOrDefault(u =>
                    u.NombreUsuario == txtUsuario.Text.Trim() &&
                    u.PasswordHash == hash &&
                    u.Activo);

            if (usuario == null)
            {
                MessageBox.Show("Credenciales incorrectas");
                return;
            }

            // 🔐 SESIÓN UNIFICADA
            SesionActual.IniciarSesion(usuario);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ChkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtContraseña.UseSystemPasswordChar = !chkMostrar.Checked;
        }
    }
}

using System;
using System.Windows.Forms;
using Gasolinera_Guayagas.Services;

namespace Gasolinera_Guayagas.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (AuthService.Login(txtUsuario.Text.Trim(), txtPassword.Text, out _))
            {
                Hide();
                new frmMenuPrincipal().Show();
            }
            else
            {
                MessageBox.Show(
                    "Usuario o contraseña incorrectos",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnAccesoLibre_Click(object sender, EventArgs e)
        {
            SesionActual.CerrarSesion();
            Hide();
            new frmMenuPrincipal().Show();
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

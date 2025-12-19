using System;
using System.Drawing;
using System.Windows.Forms;
using Gasolinera_Guayagas.Services;

namespace Gasolinera_Guayagas.Forms
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
            ConfigurarSesion();
            ConfigurarEstetica();
        }

        // ===================== ESTÉTICA =====================
        private void ConfigurarEstetica()
        {
            BackColor = Color.FromArgb(248, 249, 250);

            foreach (Control control in panelMenu.Controls)
            {
                if (control is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;

                    Color colorOriginal = btn.BackColor;

                    btn.MouseEnter += (s, e) =>
                    {
                        btn.BackColor = AjustarColor(colorOriginal, 15);
                    };

                    btn.MouseLeave += (s, e) =>
                    {
                        btn.BackColor = colorOriginal;
                    };
                }
            }
        }

        // 🔒 Método seguro para hover (NUNCA pasa 255)
        private Color AjustarColor(Color color, int ajuste)
        {
            int r = Math.Min(255, color.R + ajuste);
            int g = Math.Min(255, color.G + ajuste);
            int b = Math.Min(255, color.B + ajuste);
            return Color.FromArgb(r, g, b);
        }

        // ===================== SESIÓN =====================
        private void ConfigurarSesion()
        {
            if (SesionActual.Autenticado)
                lblUsuario.Text = $"👤 {SesionActual.Usuario!.NombreUsuario}";
            else
                lblUsuario.Text = "👤 Modo Invitado";
        }

        // ===================== BOTONES =====================
        private void btnVenta_Click(object sender, EventArgs e)
        {
            if (!SesionActual.Autenticado)
            {
                MessageBox.Show("❌ Debe iniciar sesión para realizar ventas",
                    "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new frmVenta();
            frm.ShowDialog();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            if (!SesionActual.Autenticado)
            {
                MessageBox.Show("❌ Debe iniciar sesión para gestionar clientes",
                    "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new frmClientes();
            frm.ShowDialog();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            if (!SesionActual.Autenticado)
            {
                MessageBox.Show("❌ Debe iniciar sesión para gestionar combustibles",
                    "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new frmCombustibles();
            frm.ShowDialog();
        }

        private void btnProductosAdicionales_Click(object sender, EventArgs e)
        {
            if (!SesionActual.Autenticado)
            {
                MessageBox.Show("❌ Debe iniciar sesión para gestionar productos adicionales",
                    "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new frmProductosAdicionales();
            frm.ShowDialog();
        }

        private void btnConsultas_Click(object sender, EventArgs e)
        {
            if (!SesionActual.Autenticado)
            {
                MessageBox.Show("❌ Debe iniciar sesión para ver consultas",
                    "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new frmConsultas();
            frm.ShowDialog();
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            if (!SesionActual.Autenticado)
            {
                MessageBox.Show("❌ Debe iniciar sesión para gestionar empleados",
                    "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new frmEmpleados();
            frm.ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "¿Desea cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                SesionActual.CerrarSesion();
                Hide();
                new frmLogin().ShowDialog();
                Close();
            }
        }

        private void frmMenuPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show(
                "¿Desea salir de la aplicación?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}

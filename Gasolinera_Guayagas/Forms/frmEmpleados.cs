using Gasolinera_Guayagas.Models;
using Gasolinera_Guayagas.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    public partial class frmEmpleados : Form
    {
        private readonly DatabaseContext db = new DatabaseContext();
        private int empleadoIdActual = 0;

        public frmEmpleados()
        {
            InitializeComponent();
            CargarEmpleados();
        }

        private void CargarEmpleados()
        {
            dgvEmpleados.Rows.Clear();

            var empleados = db.Empleados
                .Where(e => e.Activo)
                .Select(e => new
                {
                    e.EmpleadoId,
                    e.Cedula,
                    Nombre = e.Nombres + " " + e.Apellidos,
                    e.Email,
                    Usuario = e.Usuario != null ? e.Usuario.NombreUsuario : "(SIN USUARIO)"
                })
                .ToList();

            foreach (var e in empleados)
            {
                dgvEmpleados.Rows.Add(
                    e.EmpleadoId,
                    e.Cedula,
                    e.Nombre,
                    e.Email,
                    e.Usuario
                );
            }
        }

        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            empleadoIdActual = Convert.ToInt32(dgvEmpleados.Rows[e.RowIndex].Cells[0].Value);
            var empleado = db.Empleados.Find(empleadoIdActual);

            if (empleado == null) return;

            txtCedula.Text = empleado.Cedula;
            txtNombres.Text = empleado.Nombres;
            txtApellidos.Text = empleado.Apellidos;
            txtEmail.Text = empleado.Email;

            var usuario = db.Usuarios.FirstOrDefault(u => u.EmpleadoId == empleado.EmpleadoId);

            if (usuario != null)
            {
                txtUsuario.Text = usuario.NombreUsuario;
            }
            else
            {
                txtUsuario.Clear();
            }

            txtPassword.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Empleado empleado;

            if (empleadoIdActual == 0)
            {
                empleado = new Empleado
                {
                    Cedula = txtCedula.Text.Trim(),
                    Nombres = txtNombres.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    FechaIngreso = DateTime.Now,
                    Activo = true
                };

                db.Empleados.Add(empleado);
                db.SaveChanges();
            }
            else
            {
                empleado = db.Empleados.Find(empleadoIdActual)!;
                empleado.Cedula = txtCedula.Text.Trim();
                empleado.Nombres = txtNombres.Text.Trim();
                empleado.Apellidos = txtApellidos.Text.Trim();
                empleado.Email = txtEmail.Text.Trim();
            }

            var usuario = db.Usuarios.FirstOrDefault(u => u.EmpleadoId == empleado.EmpleadoId);

            if (usuario == null)
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Debe asignar una contraseña", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                usuario = new Usuario
                {
                    NombreUsuario = txtUsuario.Text.Trim(),
                    PasswordHash = SeguridadService.CalcularSHA256(txtPassword.Text),
                    EmpleadoId = empleado.EmpleadoId,
                    Activo = true
                };

                db.Usuarios.Add(usuario);
            }
            else
            {
                usuario.NombreUsuario = txtUsuario.Text.Trim();

                if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    usuario.PasswordHash = SeguridadService.CalcularSHA256(txtPassword.Text);
                }
            }

            db.SaveChanges();
            Limpiar();
            CargarEmpleados();

            MessageBox.Show("Empleado guardado correctamente", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (empleadoIdActual == 0) return;

            if (MessageBox.Show("¿Eliminar empleado y su usuario?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var empleado = db.Empleados.Find(empleadoIdActual);
            if (empleado == null) return;

            var usuario = db.Usuarios.FirstOrDefault(u => u.EmpleadoId == empleado.EmpleadoId);
            if (usuario != null)
                db.Usuarios.Remove(usuario);

            empleado.Activo = false;

            db.SaveChanges();
            Limpiar();
            CargarEmpleados();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void Limpiar()
        {
            empleadoIdActual = 0;
            txtCedula.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtEmail.Clear();
            txtUsuario.Clear();
            txtPassword.Clear();
        }
    }
}

using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using Gasolinera_Guayagas.Models;

namespace Gasolinera_Guayagas
{
    public partial class frmSeleccionEmpleado : Form
    {
        private readonly DatabaseContext db = new DatabaseContext();

        public Empleado? EmpleadoSeleccionado { get; private set; }

        public frmSeleccionEmpleado()
        {
            InitializeComponent();
            CargarEmpleados();
        }

        private void CargarEmpleados()
        {
            try
            {
                dataGridEmpleados.Rows.Clear();

                var empleados = db.Empleados
                    .Include(e => e.Usuario)
                    .Where(e => e.Activo)
                    .ToList();

                foreach (var emp in empleados)
                {
                    string tieneUsuario = emp.Usuario != null ? "Sí" : "No";

                    dataGridEmpleados.Rows.Add(
                        emp.EmpleadoId,
                        emp.Cedula,
                        $"{emp.Nombres} {emp.Apellidos}",
                        emp.Celular,
                        tieneUsuario
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar empleados:\n{ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dataGridEmpleados.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Seleccione un empleado",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int empleadoId = Convert.ToInt32(
                dataGridEmpleados.SelectedRows[0].Cells["colId"].Value
            );

            EmpleadoSeleccionado = db.Empleados
                .Include(e => e.Usuario)
                .FirstOrDefault(e => e.EmpleadoId == empleadoId);

            if (EmpleadoSeleccionado == null)
            {
                MessageBox.Show(
                    "Empleado no encontrado",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            foreach (DataGridViewRow fila in dataGridEmpleados.Rows)
            {
                if (fila.IsNewRow) continue;

                fila.Visible = fila.Cells.Cast<DataGridViewCell>()
                    .Any(c => c.Value != null &&
                              c.Value.ToString()!.ToLower().Contains(filtro));
            }
        }
    }
}

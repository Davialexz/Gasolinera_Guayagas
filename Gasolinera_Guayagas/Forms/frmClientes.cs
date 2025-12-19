using Gasolinera_Guayagas.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    public partial class frmClientes : Form
    {
        private readonly DatabaseContext db = new DatabaseContext();
        private int clienteSeleccionadoId = 0;

        public frmClientes()
        {
            InitializeComponent();
            CargarTiposVehiculo();
            CargarClientes();
        }

        // ===================== CARGAS =====================
        private void CargarTiposVehiculo()
        {
            cmbTipoVehiculo.DataSource = Enum.GetValues(typeof(TipoVehiculo));
        }

        private void CargarClientes(string filtro = "")
        {
            var clientes = db.Clientes
                .Where(c => c.Activo &&
                    (c.Cedula.Contains(filtro) ||
                     c.Nombres.Contains(filtro) ||
                     c.Apellidos.Contains(filtro) ||
                     c.Placa.Contains(filtro)))
                .OrderBy(c => c.Nombres)
                .ToList();

            dgvClientes.Rows.Clear();

            foreach (var c in clientes)
            {
                dgvClientes.Rows.Add(
                    c.ClienteId,
                    c.Cedula,
                    $"{c.Nombres} {c.Apellidos}",
                    c.Celular,
                    c.Email,
                    c.Placa,
                    c.TipoVehiculo.ToString(),
                    c.Activo ? "Activo" : "Inactivo"
                );
            }

            lblTotalClientes.Text = $"Total clientes: {clientes.Count}";
        }

        // ===================== EVENTOS =====================
        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarClientes(txtBuscar.Text.Trim());
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            clienteSeleccionadoId = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["colId"].Value);

            var cliente = db.Clientes.Find(clienteSeleccionadoId);
            if (cliente == null) return;

            txtCedula.Text = cliente.Cedula;
            txtNombres.Text = cliente.Nombres;
            txtApellidos.Text = cliente.Apellidos;
            txtCelular.Text = cliente.Celular;
            txtEmail.Text = cliente.Email;
            txtPlaca.Text = cliente.Placa;
            cmbTipoVehiculo.SelectedItem = cliente.TipoVehiculo;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                MessageBox.Show("❌ La cédula es obligatoria");
                return;
            }

            Cliente cliente;

            if (clienteSeleccionadoId == 0)
            {
                cliente = new Cliente();
                db.Clientes.Add(cliente);
            }
            else
            {
                cliente = db.Clientes.Find(clienteSeleccionadoId)!;
            }

            cliente.Cedula = txtCedula.Text.Trim();
            cliente.Nombres = txtNombres.Text.Trim();
            cliente.Apellidos = txtApellidos.Text.Trim();
            cliente.Celular = txtCelular.Text.Trim();
            cliente.Email = txtEmail.Text.Trim();
            cliente.Placa = txtPlaca.Text.Trim();
            cliente.TipoVehiculo = (TipoVehiculo)cmbTipoVehiculo.SelectedItem!;
            cliente.Activo = true;

            db.SaveChanges();

            MessageBox.Show("✅ Cliente guardado correctamente");
            LimpiarFormulario();
            CargarClientes();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionadoId == 0)
            {
                MessageBox.Show("Seleccione un cliente");
                return;
            }

            if (MessageBox.Show(
                "¿Desea eliminar este cliente?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            var cliente = db.Clientes.Find(clienteSeleccionadoId);
            if (cliente == null) return;

            // 🔥 SOLO desactivar cliente
            cliente.Activo = false;

            db.SaveChanges();

            MessageBox.Show("🗑 Cliente desactivado");
            LimpiarFormulario();
            CargarClientes();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        // ===================== UTIL =====================
        private void LimpiarFormulario()
        {
            clienteSeleccionadoId = 0;

            txtCedula.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtCelular.Clear();
            txtEmail.Clear();
            txtPlaca.Clear();

            cmbTipoVehiculo.SelectedIndex = 0;
        }
    }
}

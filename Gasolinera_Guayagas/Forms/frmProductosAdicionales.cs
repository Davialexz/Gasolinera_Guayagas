using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Gasolinera_Guayagas.Models;

namespace Gasolinera_Guayagas
{
    public partial class frmProductosAdicionales : Form
    {
        private readonly DatabaseContext db = new DatabaseContext();
        private int productoIdActual = 0;

        public frmProductosAdicionales()
        {
            InitializeComponent();
            CargarProductos();
            ConfigurarEstetica();
        }

        private void ConfigurarEstetica()
        {
            // Configurar DataGridView
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.GridColor = Color.FromArgb(229, 229, 229);
            dgvProductos.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 74, 173);
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void CargarProductos()
        {
            try
            {
                dgvProductos.Rows.Clear();
                var productos = db.ProductosAdicionales.ToList();

                foreach (var p in productos)
                {
                    dgvProductos.Rows.Add(
                        p.ProductoAdicionalId,
                        p.Nombre,
                        p.Precio.ToString("C2"),
                        p.Activo ? "✅ Activo" : "❌ Inactivo"
                    );
                }

                lblTotal.Text = $"Total productos: {productos.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            try
            {
                if (productoIdActual == 0)
                {
                    // NUEVO PRODUCTO
                    var nuevoProducto = new ProductoAdicional
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Precio = decimal.Parse(txtPrecio.Text),
                        Activo = true
                    };

                    db.ProductosAdicionales.Add(nuevoProducto);
                    MessageBox.Show("✅ Producto creado exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // EDITAR PRODUCTO
                    var producto = db.ProductosAdicionales.Find(productoIdActual);
                    if (producto != null)
                    {
                        producto.Nombre = txtNombre.Text.Trim();
                        producto.Precio = decimal.Parse(txtPrecio.Text);
                        MessageBox.Show("✅ Producto actualizado exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                db.SaveChanges();
                LimpiarFormulario();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("❌ El nombre del producto es requerido", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("❌ Ingrese un precio válido mayor a 0", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return false;
            }

            return true;
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            productoIdActual = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells[0].Value);
            var producto = db.ProductosAdicionales.Find(productoIdActual);

            if (producto != null)
            {
                txtNombre.Text = producto.Nombre;
                txtPrecio.Text = producto.Precio.ToString("F2");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (productoIdActual == 0)
            {
                MessageBox.Show("❌ Seleccione un producto para eliminar", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var resultado = MessageBox.Show($"⚠️ ¿Está seguro de ELIMINAR PERMANENTEMENTE este producto?\n\nEsta acción no se puede deshacer.",
                "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    var producto = db.ProductosAdicionales.Find(productoIdActual);
                    if (producto != null)
                    {
                        db.ProductosAdicionales.Remove(producto);
                        db.SaveChanges();
                        MessageBox.Show("✅ Producto eliminado permanentemente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormulario();
                        CargarProductos();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            productoIdActual = 0;
            txtNombre.Clear();
            txtPrecio.Text = "0.00";
            txtNombre.Focus();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim().ToLower();

            foreach (DataGridViewRow fila in dgvProductos.Rows)
            {
                if (fila.IsNewRow) continue;

                bool visible = false;
                foreach (DataGridViewCell celda in fila.Cells)
                {
                    if (celda.Value != null && celda.Value.ToString().ToLower().Contains(filtro))
                    {
                        visible = true;
                        break;
                    }
                }
                fila.Visible = visible;
            }
        }

        private void frmProductosAdicionales_Load(object sender, EventArgs e)
        {

        }
    }
}
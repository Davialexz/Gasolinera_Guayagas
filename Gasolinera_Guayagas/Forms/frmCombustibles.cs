using System;
using System.Linq;
using System.Windows.Forms;
using Gasolinera_Guayagas.Models;

namespace Gasolinera_Guayagas
{
    public partial class frmCombustibles : Form
    {
        private readonly DatabaseContext db = new DatabaseContext();
        private int combustibleIdSeleccionado = 0;

        public frmCombustibles()
        {
            InitializeComponent();
            CargarCombustibles();
        }

        // ===================== CARGAR =====================
        private void CargarCombustibles()
        {
            dataGridCombustibles.Rows.Clear();

            var lista = db.Combustibles.ToList();

            foreach (var c in lista)
            {
                dataGridCombustibles.Rows.Add(
                    c.CombustibleId,
                    c.Tipo,
                    c.PrecioGalon.ToString("F2"),
                    c.ExistenciaGalones.ToString("F2"),
                    c.Activo ? "Activo" : "Inactivo"
                );
            }
        }

        // ===================== GUARDAR =====================
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarDatos()) return;

            if (combustibleIdSeleccionado == 0)
            {
                Combustible nuevo = new Combustible
                {
                    Tipo = txtTipo.Text.Trim(),
                    PrecioGalon = decimal.Parse(txtPrecio.Text),
                    ExistenciaGalones = decimal.Parse(txtExistencia.Text),
                    Activo = true
                };

                db.Combustibles.Add(nuevo);
            }
            else
            {
                var combustible = db.Combustibles.Find(combustibleIdSeleccionado);
                if (combustible == null) return;

                combustible.Tipo = txtTipo.Text.Trim();
                combustible.PrecioGalon = decimal.Parse(txtPrecio.Text);
                combustible.ExistenciaGalones = decimal.Parse(txtExistencia.Text);
            }

            db.SaveChanges();
            Limpiar();
            CargarCombustibles();
        }

        // ===================== SELECCIONAR =====================
        private void dataGridCombustibles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            combustibleIdSeleccionado = Convert.ToInt32(
                dataGridCombustibles.Rows[e.RowIndex].Cells[0].Value
            );

            var combustible = db.Combustibles.Find(combustibleIdSeleccionado);
            if (combustible == null) return;

            txtTipo.Text = combustible.Tipo;
            txtPrecio.Text = combustible.PrecioGalon.ToString("F2");
            txtExistencia.Text = combustible.ExistenciaGalones.ToString("F2");
        }

        // ===================== ELIMINAR =====================
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (combustibleIdSeleccionado == 0) return;

            var combustible = db.Combustibles.Find(combustibleIdSeleccionado);
            if (combustible == null) return;

            combustible.Activo = false;
            db.SaveChanges();

            Limpiar();
            CargarCombustibles();
        }

        // ===================== VALIDAR =====================
        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtTipo.Text))
            {
                MessageBox.Show("Ingrese el tipo de combustible");
                return false;
            }

            if (!decimal.TryParse(txtPrecio.Text, out _))
            {
                MessageBox.Show("Precio inválido");
                return false;
            }

            if (!decimal.TryParse(txtExistencia.Text, out _))
            {
                MessageBox.Show("Existencia inválida");
                return false;
            }

            return true;
        }

        // ===================== LIMPIAR =====================
        private void Limpiar()
        {
            combustibleIdSeleccionado = 0;
            txtTipo.Clear();
            txtPrecio.Text = "0.00";
            txtExistencia.Text = "0.00";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}

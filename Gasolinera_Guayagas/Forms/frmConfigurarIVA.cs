using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    public partial class frmConfigurarIVA : Form
    {
        public decimal PorcentajeIVA { get; private set; }

        public frmConfigurarIVA(decimal ivaActual)
        {
            InitializeComponent();
            PorcentajeIVA = ivaActual;
            nudPorcentajeIVA.Value = (decimal)(ivaActual * 100);
            ConfigurarEstetica();
        }

        private void ConfigurarEstetica()
        {
            // Configurar colores corporativos
            this.BackColor = Color.White;

            // Configurar NumericUpDown
            nudPorcentajeIVA.BackColor = Color.White;
            nudPorcentajeIVA.ForeColor = Color.FromArgb(33, 37, 41);
            nudPorcentajeIVA.BorderStyle = BorderStyle.FixedSingle;

            // Configurar botones
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Configurar labels
            lblTitulo.ForeColor = Color.FromArgb(0, 74, 173);
            lblPorcentaje.ForeColor = Color.FromArgb(33, 37, 41);
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (nudPorcentajeIVA.Value <= 0 || nudPorcentajeIVA.Value > 100)
            {
                MessageBox.Show("❌ El porcentaje de IVA debe estar entre 0.01 y 100",
                    "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PorcentajeIVA = nudPorcentajeIVA.Value / 100;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void frmConfigurarIVA_Load(object sender, EventArgs e)
        {
            // Centrar el formulario en la pantalla
            this.CenterToParent();
        }

        private void nudPorcentajeIVA_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, punto decimal y control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Solo permitir un punto decimal
            if (e.KeyChar == '.' && (sender as NumericUpDown).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void nudPorcentajeIVA_Enter(object sender, EventArgs e)
        {
            nudPorcentajeIVA.Select(0, nudPorcentajeIVA.Text.Length);
        }
    }
}
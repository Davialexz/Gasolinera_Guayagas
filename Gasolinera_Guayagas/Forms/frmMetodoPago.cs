using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    public partial class frmMetodoPago : Form
    {
        public string MetodoPagoSeleccionado { get; private set; }

        public frmMetodoPago()
        {
            InitializeComponent();
        }

        private void btnEfectivo_Click(object sender, EventArgs e)
        {
            MetodoPagoSeleccionado = "Efectivo";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnDebito_Click(object sender, EventArgs e)
        {
            MetodoPagoSeleccionado = "Débito";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            MetodoPagoSeleccionado = "Crédito";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmMetodoPago_Load(object sender, EventArgs e)
        {

        }
    }
}
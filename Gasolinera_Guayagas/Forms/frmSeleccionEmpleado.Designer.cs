using System.Drawing;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    partial class frmSeleccionEmpleado
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private TextBox txtBuscar;
        private DataGridView dataGridEmpleados;
        private Button btnSeleccionar;
        private Button btnCancelar;

        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colCedula;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colCelular;
        private DataGridViewTextBoxColumn colUsuario;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            txtBuscar = new TextBox();
            dataGridEmpleados = new DataGridView();
            btnSeleccionar = new Button();
            btnCancelar = new Button();

            colId = new DataGridViewTextBoxColumn();
            colCedula = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colCelular = new DataGridViewTextBoxColumn();
            colUsuario = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)dataGridEmpleados).BeginInit();
            SuspendLayout();

            lblTitulo.Text = "SELECCIONAR EMPLEADO";
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Size = new Size(540, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            txtBuscar.PlaceholderText = "Buscar por cédula o nombre...";
            txtBuscar.Location = new Point(20, 60);
            txtBuscar.Size = new Size(300, 27);
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            dataGridEmpleados.Location = new Point(20, 100);
            dataGridEmpleados.Size = new Size(540, 260);
            dataGridEmpleados.ReadOnly = true;
            dataGridEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridEmpleados.RowHeadersVisible = false;
            dataGridEmpleados.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colCedula, colNombre, colCelular, colUsuario
            });

            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.FillWeight = 40;

            colCedula.HeaderText = "Cédula";
            colCedula.Name = "colCedula";

            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";

            colCelular.HeaderText = "Celular";
            colCelular.Name = "colCelular";

            colUsuario.HeaderText = "Tiene Usuario";
            colUsuario.Name = "colUsuario";

            btnSeleccionar.Text = "SELECCIONAR";
            btnSeleccionar.Location = new Point(150, 380);
            btnSeleccionar.Size = new Size(120, 35);
            btnSeleccionar.Click += btnSeleccionar_Click;

            btnCancelar.Text = "CANCELAR";
            btnCancelar.Location = new Point(290, 380);
            btnCancelar.Size = new Size(120, 35);
            btnCancelar.Click += btnCancelar_Click;

            ClientSize = new Size(580, 440);
            Controls.Add(lblTitulo);
            Controls.Add(txtBuscar);
            Controls.Add(dataGridEmpleados);
            Controls.Add(btnSeleccionar);
            Controls.Add(btnCancelar);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Seleccionar Empleado";

            ((System.ComponentModel.ISupportInitialize)dataGridEmpleados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

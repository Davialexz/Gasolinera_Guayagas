namespace Gasolinera_Guayagas
{
    partial class frmEmpleados
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label lblTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelForm = new System.Windows.Forms.Panel();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.txtNombres = new System.Windows.Forms.TextBox();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();

            // FORM
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Text = "Gestión de Empleados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);

            // PANEL FORM
            panelForm.SetBounds(20, 20, 350, 600);
            panelForm.BackColor = System.Drawing.Color.White;
            panelForm.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblTitulo, txtCedula, txtNombres, txtApellidos,
                txtEmail, txtUsuario, txtPassword, btnGuardar, btnEliminar
            });

            // TITLE
            lblTitulo.Text = "EMPLEADO";
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitulo.SetBounds(20, 20, 300, 30);

            // INPUTS
            int y = 70;
            foreach (var tb in new[] { txtCedula, txtNombres, txtApellidos, txtEmail, txtUsuario, txtPassword })
            {
                tb.SetBounds(20, y, 300, 30);
                tb.Font = new System.Drawing.Font("Segoe UI", 10F);
                y += 45;
            }

            txtCedula.PlaceholderText = "Cédula";
            txtNombres.PlaceholderText = "Nombres";
            txtApellidos.PlaceholderText = "Apellidos";
            txtEmail.PlaceholderText = "Email";
            txtUsuario.PlaceholderText = "Usuario";
            txtPassword.PlaceholderText = "Contraseña";
            txtPassword.PasswordChar = '●';

            // BUTTONS
            btnGuardar.Text = "💾 GUARDAR";
            btnGuardar.SetBounds(20, y + 10, 300, 40);
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(25, 135, 84);
            btnGuardar.ForeColor = System.Drawing.Color.White;
            btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardar.Click += btnGuardar_Click;

            btnEliminar.Text = "🗑 ELIMINAR";
            btnEliminar.SetBounds(20, y + 60, 300, 40);
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            btnEliminar.ForeColor = System.Drawing.Color.White;
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.Click += btnEliminar_Click;

            // PANEL GRID
            panelGrid.SetBounds(390, 20, 590, 600);
            panelGrid.BackColor = System.Drawing.Color.White;

            dgvEmpleados.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvEmpleados.ReadOnly = true;
            dgvEmpleados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvEmpleados.RowHeadersVisible = false;
            dgvEmpleados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpleados.Columns.Add("Id", "ID");
            dgvEmpleados.Columns.Add("Cedula", "Cédula");
            dgvEmpleados.Columns.Add("Nombre", "Nombre");
            dgvEmpleados.Columns.Add("Email", "Email");
            dgvEmpleados.Columns.Add("Usuario", "Usuario");
            dgvEmpleados.CellClick += dgvEmpleados_CellClick;

            panelGrid.Controls.Add(dgvEmpleados);

            Controls.Add(panelForm);
            Controls.Add(panelGrid);
        }
    }
}

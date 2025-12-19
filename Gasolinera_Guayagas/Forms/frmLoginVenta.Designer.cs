using System.Drawing;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    partial class frmLoginVenta
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblContraseña;
        private TextBox txtContraseña;
        private CheckBox chkMostrar;
        private Button btnIngresar;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblContraseña = new Label();
            txtContraseña = new TextBox();
            chkMostrar = new CheckBox();
            btnIngresar = new Button();
            btnCancelar = new Button();
            SuspendLayout();

            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(0, 74, 173);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Size = new Size(300, 30);
            lblTitulo.Text = "AUTORIZAR VENTA";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            lblUsuario.Text = "Usuario:";
            lblUsuario.Location = new Point(30, 70);

            txtUsuario.Location = new Point(120, 70);
            txtUsuario.Size = new Size(180, 25);

            lblContraseña.Text = "Contraseña:";
            lblContraseña.Location = new Point(30, 110);

            txtContraseña.Location = new Point(120, 110);
            txtContraseña.Size = new Size(180, 25);
            txtContraseña.UseSystemPasswordChar = true;

            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.Location = new Point(120, 140);
            chkMostrar.CheckedChanged += ChkMostrar_CheckedChanged;

            btnIngresar.Text = "AUTORIZAR";
            btnIngresar.BackColor = Color.FromArgb(40, 167, 69);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Location = new Point(40, 180);
            btnIngresar.Size = new Size(120, 35);
            btnIngresar.Click += BtnIngresar_Click;

            btnCancelar.Text = "CANCELAR";
            btnCancelar.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Location = new Point(180, 180);
            btnCancelar.Size = new Size(120, 35);
            btnCancelar.Click += BtnCancelar_Click;

            ClientSize = new Size(340, 240);
            Controls.AddRange(new Control[]
            {
                lblTitulo, lblUsuario, txtUsuario,
                lblContraseña, txtContraseña,
                chkMostrar, btnIngresar, btnCancelar
            });

            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Autorización de Venta";
            ResumeLayout(false);
        }
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace Gasolinera_Guayagas.Forms
{
    partial class frmRegistroRapido
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtCedula;
        private TextBox txtNombres;
        private TextBox txtApellidos;
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private Button btnRegistrar;
        private Label lblTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtCedula = new TextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            btnRegistrar = new Button();
            lblTitulo = new Label();

            SuspendLayout();

            lblTitulo.Text = "REGISTRO RÁPIDO";
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(60, 20);
            lblTitulo.Size = new Size(280, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;

            txtCedula.PlaceholderText = "Cédula";
            txtCedula.Location = new Point(80, 70);
            txtCedula.Size = new Size(240, 27);

            txtNombres.PlaceholderText = "Nombres";
            txtNombres.Location = new Point(80, 110);
            txtNombres.Size = new Size(240, 27);

            txtApellidos.PlaceholderText = "Apellidos";
            txtApellidos.Location = new Point(80, 150);
            txtApellidos.Size = new Size(240, 27);

            txtUsuario.PlaceholderText = "Usuario";
            txtUsuario.Location = new Point(80, 190);
            txtUsuario.Size = new Size(240, 27);

            txtPassword.PlaceholderText = "Contraseña";
            txtPassword.Location = new Point(80, 230);
            txtPassword.Size = new Size(240, 27);
            txtPassword.UseSystemPasswordChar = true;

            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.Location = new Point(80, 270);
            btnRegistrar.Size = new Size(240, 35);
            btnRegistrar.Click += btnRegistrar_Click;

            ClientSize = new Size(400, 340);
            Controls.Add(lblTitulo);
            Controls.Add(txtCedula);
            Controls.Add(txtNombres);
            Controls.Add(txtApellidos);
            Controls.Add(txtUsuario);
            Controls.Add(txtPassword);
            Controls.Add(btnRegistrar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registro Rápido - GuayaGas";

            ResumeLayout(false);
        }
    }
}

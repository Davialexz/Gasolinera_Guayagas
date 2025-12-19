namespace Gasolinera_Guayagas.Forms
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Button btnAccesoLibre;
        private System.Windows.Forms.CheckBox chkMostrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtUsuario = new System.Windows.Forms.TextBox();
            txtPassword = new System.Windows.Forms.TextBox();
            lblUsuario = new System.Windows.Forms.Label();
            lblPassword = new System.Windows.Forms.Label();
            btnIngresar = new System.Windows.Forms.Button();
            btnAccesoLibre = new System.Windows.Forms.Button();
            chkMostrar = new System.Windows.Forms.CheckBox();
            SuspendLayout();

            // txtUsuario
            txtUsuario.Location = new System.Drawing.Point(120, 35);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new System.Drawing.Size(180, 23);

            // txtPassword
            txtPassword.Location = new System.Drawing.Point(120, 75);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(180, 23);
            txtPassword.UseSystemPasswordChar = true;

            // lblUsuario
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new System.Drawing.Point(30, 38);
            lblUsuario.Text = "Usuario";

            // lblPassword
            lblPassword.AutoSize = true;
            lblPassword.Location = new System.Drawing.Point(30, 78);
            lblPassword.Text = "Contraseña";

            // btnIngresar
            btnIngresar.Location = new System.Drawing.Point(120, 140);
            btnIngresar.Size = new System.Drawing.Size(180, 30);
            btnIngresar.Text = "Ingresar";
            btnIngresar.Click += btnIngresar_Click;

            // btnAccesoLibre
            btnAccesoLibre.Location = new System.Drawing.Point(120, 180);
            btnAccesoLibre.Size = new System.Drawing.Size(180, 30);
            btnAccesoLibre.Text = "Acceso sin usuario";
            btnAccesoLibre.Click += btnAccesoLibre_Click;

            // chkMostrar
            chkMostrar.AutoSize = true;
            chkMostrar.Location = new System.Drawing.Point(120, 105);
            chkMostrar.Text = "Mostrar contraseña";
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;

            // frmLogin
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(350, 250);
            Controls.Add(chkMostrar);
            Controls.Add(btnAccesoLibre);
            Controls.Add(btnIngresar);
            Controls.Add(lblPassword);
            Controls.Add(lblUsuario);
            Controls.Add(txtPassword);
            Controls.Add(txtUsuario);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Inicio de Sesión";
            FormClosing += frmLogin_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

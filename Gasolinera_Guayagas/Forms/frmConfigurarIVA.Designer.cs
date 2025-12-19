namespace Gasolinera_Guayagas
{
    partial class frmConfigurarIVA
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            nudPorcentajeIVA = new NumericUpDown();
            btnAceptar = new Button();
            btnCancelar = new Button();
            lblTitulo = new Label();
            lblPorcentaje = new Label();
            ((System.ComponentModel.ISupportInitialize)nudPorcentajeIVA).BeginInit();
            SuspendLayout();
            // 
            // nudPorcentajeIVA
            // 
            nudPorcentajeIVA.DecimalPlaces = 2;
            nudPorcentajeIVA.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudPorcentajeIVA.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
            nudPorcentajeIVA.Location = new Point(149, 99);
            nudPorcentajeIVA.Margin = new Padding(3, 5, 3, 5);
            nudPorcentajeIVA.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
            nudPorcentajeIVA.Name = "nudPorcentajeIVA";
            nudPorcentajeIVA.Size = new Size(120, 30);
            nudPorcentajeIVA.TabIndex = 0;
            nudPorcentajeIVA.TextAlign = HorizontalAlignment.Center;
            nudPorcentajeIVA.Value = new decimal(new int[] { 12, 0, 0, 0 });
            nudPorcentajeIVA.Enter += nudPorcentajeIVA_Enter;
            nudPorcentajeIVA.KeyPress += nudPorcentajeIVA_KeyPress;
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.FromArgb(25, 135, 84);
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Location = new Point(50, 175);
            btnAceptar.Margin = new Padding(3, 5, 3, 5);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(120, 56);
            btnAceptar.TabIndex = 1;
            btnAceptar.Text = "✅ ACEPTAR";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(220, 53, 69);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(190, 175);
            btnCancelar.Margin = new Padding(3, 5, 3, 5);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(120, 56);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "❌ CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(0, 74, 173);
            lblTitulo.Location = new Point(20, 25);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(320, 50);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "CONFIGURAR IVA";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.AutoSize = true;
            lblPorcentaje.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPorcentaje.Location = new Point(30, 101);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(113, 23);
            lblPorcentaje.TabIndex = 4;
            lblPorcentaje.Text = "Porcentaje %:";
            // 
            // frmConfigurarIVA
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(360, 262);
            Controls.Add(lblPorcentaje);
            Controls.Add(lblTitulo);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(nudPorcentajeIVA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 5, 3, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmConfigurarIVA";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configurar IVA";
            Load += frmConfigurarIVA_Load;
            ((System.ComponentModel.ISupportInitialize)nudPorcentajeIVA).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudPorcentajeIVA;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblPorcentaje;
    }
}
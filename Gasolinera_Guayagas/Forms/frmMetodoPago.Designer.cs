using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    partial class frmMetodoPago
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Button btnEfectivo;
        private Button btnDebito;
        private Button btnCredito;
        private Button btnCancelar;
        private Panel panelPago;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            btnEfectivo = new Button();
            btnDebito = new Button();
            btnCredito = new Button();
            btnCancelar = new Button();
            panelPago = new Panel();
            panelPago.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(0, 74, 173);
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(310, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "SELECCIONE MÉTODO DE PAGO";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEfectivo
            // 
            btnEfectivo.BackColor = Color.FromArgb(25, 135, 84);
            btnEfectivo.FlatAppearance.BorderSize = 0;
            btnEfectivo.FlatStyle = FlatStyle.Flat;
            btnEfectivo.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEfectivo.ForeColor = Color.White;
            btnEfectivo.Location = new Point(30, 70);
            btnEfectivo.Name = "btnEfectivo";
            btnEfectivo.Size = new Size(290, 45);
            btnEfectivo.TabIndex = 1;
            btnEfectivo.Text = "💰 EFECTIVO";
            btnEfectivo.UseVisualStyleBackColor = false;
            btnEfectivo.Click += btnEfectivo_Click;
            // 
            // btnDebito
            // 
            btnDebito.BackColor = Color.FromArgb(13, 110, 253);
            btnDebito.FlatAppearance.BorderSize = 0;
            btnDebito.FlatStyle = FlatStyle.Flat;
            btnDebito.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDebito.ForeColor = Color.White;
            btnDebito.Location = new Point(30, 125);
            btnDebito.Name = "btnDebito";
            btnDebito.Size = new Size(290, 45);
            btnDebito.TabIndex = 2;
            btnDebito.Text = "💳 DÉBITO";
            btnDebito.UseVisualStyleBackColor = false;
            btnDebito.Click += btnDebito_Click;
            // 
            // btnCredito
            // 
            btnCredito.BackColor = Color.FromArgb(255, 193, 7);
            btnCredito.FlatAppearance.BorderSize = 0;
            btnCredito.FlatStyle = FlatStyle.Flat;
            btnCredito.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCredito.ForeColor = Color.White;
            btnCredito.Location = new Point(30, 180);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(290, 45);
            btnCredito.TabIndex = 3;
            btnCredito.Text = "💳 CRÉDITO";
            btnCredito.UseVisualStyleBackColor = false;
            btnCredito.Click += btnCredito_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(108, 117, 125);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(30, 240);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(290, 35);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // panelPago
            // 
            panelPago.BackColor = Color.White;
            panelPago.BorderStyle = BorderStyle.FixedSingle;
            panelPago.Controls.Add(lblTitulo);
            panelPago.Controls.Add(btnEfectivo);
            panelPago.Controls.Add(btnDebito);
            panelPago.Controls.Add(btnCredito);
            panelPago.Controls.Add(btnCancelar);
            panelPago.Location = new Point(10, 10);
            panelPago.Name = "panelPago";
            panelPago.Size = new Size(350, 300);
            panelPago.TabIndex = 5;
            // 
            // frmMetodoPago
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(370, 320);
            Controls.Add(panelPago);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMetodoPago";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Método de Pago";
            Load += frmMetodoPago_Load;
            panelPago.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    partial class frmVenta
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelPrincipal;
        private Panel panelIzquierdo;
        private Panel panelDerecho;

        private GroupBox gbCliente;
        private Label lblCedula;
        private TextBox txtCedula;
        private Label lblPlaca;
        private TextBox txtPlaca;
        private Button btnBuscarCliente;
        private GroupBox gbInfoCliente;
        private Label lblNombreCliente;
        private Label lblInfoCelular;
        private Label lblInfoVehiculo;

        private GroupBox gbCombustible;
        private Label lblTipoCombustible;
        private ComboBox cmbCombustible;
        private Label lblGalones;
        private TextBox txtGalones;

        private GroupBox gbProductos;
        private ListBox lstProductos;
        private DataGridView dgvProductos;
        private Button btnAgregarProducto;
        private Button btnQuitarProducto;

        private GroupBox gbTotales;
        private Label lblSubtotalComb;
        private Label lblSubtotalProd;
        private Label lblSubtotalTotal;
        private Label lblIva;
        private Label lblTotal;
        private Label lblValorSubComb;
        private Label lblValorSubProd;
        private Label lblValorSubtotal;
        private Label lblValorIva;
        private Label lblValorTotal;
        private Button btnConfigurarIVA;

        private Panel panelAcciones;
        private Button btnConfirmarVenta;
        private Button btnCancelar;

        private GroupBox gbSurtidor;
        private ProgressBar pbSurtidor;
        private Label lblEstadoSurtidor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ============= CONFIGURACIÓN DEL FORMULARIO =============
            this.Text = "Sistema de Ventas - GuayaGas";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(1000, 650);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Padding = new Padding(20);

            // ============= PANEL PRINCIPAL =============
            panelPrincipal = new Panel();
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.BackColor = Color.White;
            panelPrincipal.BorderStyle = BorderStyle.FixedSingle;

            // ============= PANEL IZQUIERDO =============
            panelIzquierdo = new Panel();
            panelIzquierdo.Size = new Size(480, 580);
            panelIzquierdo.Location = new Point(20, 20);
            panelIzquierdo.BackColor = Color.Transparent;

            // ============= PANEL DERECHO =============
            panelDerecho = new Panel();
            panelDerecho.Size = new Size(460, 580);
            panelDerecho.Location = new Point(520, 20);
            panelDerecho.BackColor = Color.Transparent;

            // ============= GRUPO CLIENTE =============
            gbCliente = new GroupBox();
            gbCliente.Text = "Datos del Cliente";
            gbCliente.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbCliente.ForeColor = Color.FromArgb(64, 64, 64);
            gbCliente.Size = new Size(460, 150);
            gbCliente.Location = new Point(10, 10);

            lblCedula = new Label();
            lblCedula.Text = "Cédula:";
            lblCedula.Font = new Font("Segoe UI", 9);
            lblCedula.Location = new Point(20, 35);
            lblCedula.Size = new Size(80, 20);

            txtCedula = new TextBox();
            txtCedula.Location = new Point(100, 30);
            txtCedula.Size = new Size(160, 25);
            txtCedula.Font = new Font("Segoe UI", 9);

            lblPlaca = new Label();
            lblPlaca.Text = "Placa:";
            lblPlaca.Font = new Font("Segoe UI", 9);
            lblPlaca.Location = new Point(20, 70);
            lblPlaca.Size = new Size(80, 20);

            txtPlaca = new TextBox();
            txtPlaca.Location = new Point(100, 65);
            txtPlaca.Size = new Size(160, 25);
            txtPlaca.Font = new Font("Segoe UI", 9);

            btnBuscarCliente = new Button();
            btnBuscarCliente.Text = "Buscar Cliente";
            btnBuscarCliente.Location = new Point(280, 30);
            btnBuscarCliente.Size = new Size(160, 60);
            btnBuscarCliente.BackColor = Color.FromArgb(52, 152, 219);
            btnBuscarCliente.ForeColor = Color.White;
            btnBuscarCliente.Font = new Font("Segoe UI", 10);
            btnBuscarCliente.FlatStyle = FlatStyle.Flat;
            btnBuscarCliente.FlatAppearance.BorderSize = 0;
            btnBuscarCliente.Click += btnBuscarCliente_Click;

            gbInfoCliente = new GroupBox();
            gbInfoCliente.Text = "Información del Cliente";
            gbInfoCliente.Font = new Font("Segoe UI", 9);
            gbInfoCliente.ForeColor = Color.FromArgb(96, 96, 96);
            gbInfoCliente.Location = new Point(20, 100);
            gbInfoCliente.Size = new Size(420, 40);
            gbInfoCliente.Padding = new Padding(10, 5, 10, 5);

            lblNombreCliente = new Label();
            lblNombreCliente.Text = "Cliente: No seleccionado";
            lblNombreCliente.Font = new Font("Segoe UI", 9);
            lblNombreCliente.Location = new Point(10, 15);
            lblNombreCliente.AutoSize = true;

            lblInfoCelular = new Label();
            lblInfoCelular.Text = "Celular: -";
            lblInfoCelular.Font = new Font("Segoe UI", 9);
            lblInfoCelular.Location = new Point(180, 15);
            lblInfoCelular.AutoSize = true;

            lblInfoVehiculo = new Label();
            lblInfoVehiculo.Text = "Vehículo: -";
            lblInfoVehiculo.Font = new Font("Segoe UI", 9);
            lblInfoVehiculo.Location = new Point(280, 15);
            lblInfoVehiculo.AutoSize = true;

            gbInfoCliente.Controls.Add(lblNombreCliente);
            gbInfoCliente.Controls.Add(lblInfoCelular);
            gbInfoCliente.Controls.Add(lblInfoVehiculo);

            gbCliente.Controls.Add(lblCedula);
            gbCliente.Controls.Add(txtCedula);
            gbCliente.Controls.Add(lblPlaca);
            gbCliente.Controls.Add(txtPlaca);
            gbCliente.Controls.Add(btnBuscarCliente);
            gbCliente.Controls.Add(gbInfoCliente);

            // ============= GRUPO COMBUSTIBLE =============
            gbCombustible = new GroupBox();
            gbCombustible.Text = "Selección de Combustible";
            gbCombustible.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbCombustible.ForeColor = Color.FromArgb(64, 64, 64);
            gbCombustible.Size = new Size(460, 120);
            gbCombustible.Location = new Point(10, 170);

            lblTipoCombustible = new Label();
            lblTipoCombustible.Text = "Tipo:";
            lblTipoCombustible.Font = new Font("Segoe UI", 9);
            lblTipoCombustible.Location = new Point(20, 35);
            lblTipoCombustible.Size = new Size(80, 20);

            cmbCombustible = new ComboBox();
            cmbCombustible.Location = new Point(100, 30);
            cmbCombustible.Size = new Size(340, 25);
            cmbCombustible.Font = new Font("Segoe UI", 9);
            cmbCombustible.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCombustible.SelectedIndexChanged += cmbCombustible_SelectedIndexChanged;

            lblGalones = new Label();
            lblGalones.Text = "Galones:";
            lblGalones.Font = new Font("Segoe UI", 9);
            lblGalones.Location = new Point(20, 75);
            lblGalones.Size = new Size(80, 20);

            txtGalones = new TextBox();
            txtGalones.Location = new Point(100, 70);
            txtGalones.Size = new Size(150, 25);
            txtGalones.Font = new Font("Segoe UI", 9);
            txtGalones.TextChanged += txtGalones_TextChanged;

            gbCombustible.Controls.Add(lblTipoCombustible);
            gbCombustible.Controls.Add(cmbCombustible);
            gbCombustible.Controls.Add(lblGalones);
            gbCombustible.Controls.Add(txtGalones);

            // ============= GRUPO PRODUCTOS =============
            gbProductos = new GroupBox();
            gbProductos.Text = "Productos Adicionales";
            gbProductos.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbProductos.ForeColor = Color.FromArgb(64, 64, 64);
            gbProductos.Size = new Size(460, 280);
            gbProductos.Location = new Point(10, 300);

            lstProductos = new ListBox();
            lstProductos.Location = new Point(20, 35);
            lstProductos.Size = new Size(200, 200);
            lstProductos.Font = new Font("Segoe UI", 9);
            lstProductos.BorderStyle = BorderStyle.FixedSingle;

            dgvProductos = new DataGridView();
            dgvProductos.Location = new Point(240, 35);
            dgvProductos.Size = new Size(200, 200);
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.BorderStyle = BorderStyle.FixedSingle;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvProductos.Columns.Add("colId", "ID");
            dgvProductos.Columns.Add("colNombre", "Producto");
            dgvProductos.Columns.Add("colPrecio", "Precio");
            dgvProductos.Columns["colId"].Visible = false;

            btnAgregarProducto = new Button();
            btnAgregarProducto.Text = "Agregar";
            btnAgregarProducto.Location = new Point(20, 245);
            btnAgregarProducto.Size = new Size(200, 25);
            btnAgregarProducto.BackColor = Color.FromArgb(46, 204, 113);
            btnAgregarProducto.ForeColor = Color.White;
            btnAgregarProducto.Font = new Font("Segoe UI", 9);
            btnAgregarProducto.FlatStyle = FlatStyle.Flat;
            btnAgregarProducto.FlatAppearance.BorderSize = 0;
            btnAgregarProducto.Click += btnAgregarProducto_Click;

            btnQuitarProducto = new Button();
            btnQuitarProducto.Text = "Quitar";
            btnQuitarProducto.Location = new Point(240, 245);
            btnQuitarProducto.Size = new Size(200, 25);
            btnQuitarProducto.BackColor = Color.FromArgb(231, 76, 60);
            btnQuitarProducto.ForeColor = Color.White;
            btnQuitarProducto.Font = new Font("Segoe UI", 9);
            btnQuitarProducto.FlatStyle = FlatStyle.Flat;
            btnQuitarProducto.FlatAppearance.BorderSize = 0;
            btnQuitarProducto.Click += btnQuitarProducto_Click;

            gbProductos.Controls.Add(lstProductos);
            gbProductos.Controls.Add(dgvProductos);
            gbProductos.Controls.Add(btnAgregarProducto);
            gbProductos.Controls.Add(btnQuitarProducto);

            // ============= GRUPO TOTALES =============
            gbTotales = new GroupBox();
            gbTotales.Text = "Detalle de la Venta";
            gbTotales.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbTotales.ForeColor = Color.FromArgb(64, 64, 64);
            gbTotales.Size = new Size(440, 240);
            gbTotales.Location = new Point(10, 10);

            lblSubtotalComb = new Label();
            lblSubtotalComb.Text = "Combustible:";
            lblSubtotalComb.Font = new Font("Segoe UI", 9);
            lblSubtotalComb.Location = new Point(20, 40);
            lblSubtotalComb.Size = new Size(180, 20);

            lblSubtotalProd = new Label();
            lblSubtotalProd.Text = "Productos:";
            lblSubtotalProd.Font = new Font("Segoe UI", 9);
            lblSubtotalProd.Location = new Point(20, 70);
            lblSubtotalProd.Size = new Size(180, 20);

            lblSubtotalTotal = new Label();
            lblSubtotalTotal.Text = "Subtotal:";
            lblSubtotalTotal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSubtotalTotal.Location = new Point(20, 100);
            lblSubtotalTotal.Size = new Size(180, 20);

            lblIva = new Label();
            lblIva.Text = "IVA (12%):";
            lblIva.Font = new Font("Segoe UI", 9);
            lblIva.Location = new Point(20, 130);
            lblIva.Size = new Size(180, 20);

            lblTotal = new Label();
            lblTotal.Text = "TOTAL:";
            lblTotal.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTotal.Location = new Point(20, 160);
            lblTotal.Size = new Size(180, 25);

            lblValorSubComb = new Label();
            lblValorSubComb.Text = "$0.00";
            lblValorSubComb.Font = new Font("Segoe UI", 9);
            lblValorSubComb.Location = new Point(220, 40);
            lblValorSubComb.Size = new Size(200, 20);
            lblValorSubComb.TextAlign = ContentAlignment.MiddleRight;

            lblValorSubProd = new Label();
            lblValorSubProd.Text = "$0.00";
            lblValorSubProd.Font = new Font("Segoe UI", 9);
            lblValorSubProd.Location = new Point(220, 70);
            lblValorSubProd.Size = new Size(200, 20);
            lblValorSubProd.TextAlign = ContentAlignment.MiddleRight;

            lblValorSubtotal = new Label();
            lblValorSubtotal.Text = "$0.00";
            lblValorSubtotal.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblValorSubtotal.Location = new Point(220, 100);
            lblValorSubtotal.Size = new Size(200, 20);
            lblValorSubtotal.TextAlign = ContentAlignment.MiddleRight;

            lblValorIva = new Label();
            lblValorIva.Text = "$0.00";
            lblValorIva.Font = new Font("Segoe UI", 9);
            lblValorIva.Location = new Point(220, 130);
            lblValorIva.Size = new Size(200, 20);
            lblValorIva.TextAlign = ContentAlignment.MiddleRight;

            lblValorTotal = new Label();
            lblValorTotal.Text = "$0.00";
            lblValorTotal.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblValorTotal.ForeColor = Color.FromArgb(231, 76, 60);
            lblValorTotal.Location = new Point(220, 160);
            lblValorTotal.Size = new Size(200, 25);
            lblValorTotal.TextAlign = ContentAlignment.MiddleRight;

            btnConfigurarIVA = new Button();
            btnConfigurarIVA.Text = "Configurar IVA";
            btnConfigurarIVA.Location = new Point(20, 200);
            btnConfigurarIVA.Size = new Size(400, 30);
            btnConfigurarIVA.BackColor = Color.FromArgb(149, 165, 166);
            btnConfigurarIVA.ForeColor = Color.White;
            btnConfigurarIVA.Font = new Font("Segoe UI", 9);
            btnConfigurarIVA.FlatStyle = FlatStyle.Flat;
            btnConfigurarIVA.FlatAppearance.BorderSize = 0;
            btnConfigurarIVA.Click += btnConfigurarIVA_Click;

            gbTotales.Controls.Add(lblSubtotalComb);
            gbTotales.Controls.Add(lblSubtotalProd);
            gbTotales.Controls.Add(lblSubtotalTotal);
            gbTotales.Controls.Add(lblIva);
            gbTotales.Controls.Add(lblTotal);
            gbTotales.Controls.Add(lblValorSubComb);
            gbTotales.Controls.Add(lblValorSubProd);
            gbTotales.Controls.Add(lblValorSubtotal);
            gbTotales.Controls.Add(lblValorIva);
            gbTotales.Controls.Add(lblValorTotal);
            gbTotales.Controls.Add(btnConfigurarIVA);

            // ============= GRUPO SURTIDOR =============
            gbSurtidor = new GroupBox();
            gbSurtidor.Text = "Surtidor";
            gbSurtidor.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbSurtidor.ForeColor = Color.FromArgb(64, 64, 64);
            gbSurtidor.Size = new Size(440, 120);
            gbSurtidor.Location = new Point(10, 260);

            pbSurtidor = new ProgressBar();
            pbSurtidor.Location = new Point(20, 40);
            pbSurtidor.Size = new Size(400, 25);
            pbSurtidor.Style = ProgressBarStyle.Continuous;
            pbSurtidor.Visible = false;

            lblEstadoSurtidor = new Label();
            lblEstadoSurtidor.Text = "Listo para operar";
            lblEstadoSurtidor.Font = new Font("Segoe UI", 9);
            lblEstadoSurtidor.Location = new Point(20, 75);
            lblEstadoSurtidor.Size = new Size(400, 20);
            lblEstadoSurtidor.TextAlign = ContentAlignment.MiddleCenter;

            gbSurtidor.Controls.Add(pbSurtidor);
            gbSurtidor.Controls.Add(lblEstadoSurtidor);

            // ============= PANEL ACCIONES =============
            panelAcciones = new Panel();
            panelAcciones.Size = new Size(440, 70);
            panelAcciones.Location = new Point(10, 390);
            panelAcciones.BackColor = Color.Transparent;

            btnConfirmarVenta = new Button();
            btnConfirmarVenta.Text = "CONFIRMAR VENTA";
            btnConfirmarVenta.Location = new Point(20, 10);
            btnConfirmarVenta.Size = new Size(400, 50);
            btnConfirmarVenta.BackColor = Color.FromArgb(52, 152, 219);
            btnConfirmarVenta.ForeColor = Color.White;
            btnConfirmarVenta.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnConfirmarVenta.FlatStyle = FlatStyle.Flat;
            btnConfirmarVenta.FlatAppearance.BorderSize = 0;
            btnConfirmarVenta.Click += btnConfirmarVenta_Click;

            btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new Point(340, 470);
            btnCancelar.Size = new Size(120, 30);
            btnCancelar.BackColor = Color.Transparent;
            btnCancelar.ForeColor = Color.FromArgb(149, 165, 166);
            btnCancelar.Font = new Font("Segoe UI", 9);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += btnCancelar_Click;

            panelAcciones.Controls.Add(btnConfirmarVenta);

            panelIzquierdo.Controls.Add(gbCliente);
            panelIzquierdo.Controls.Add(gbCombustible);
            panelIzquierdo.Controls.Add(gbProductos);

            panelDerecho.Controls.Add(gbTotales);
            panelDerecho.Controls.Add(gbSurtidor);
            panelDerecho.Controls.Add(panelAcciones);

            panelPrincipal.Controls.Add(panelIzquierdo);
            panelPrincipal.Controls.Add(panelDerecho);

            this.Controls.Add(panelPrincipal);
            this.Controls.Add(btnCancelar);

            this.ResumeLayout(false);
        }
    }
}

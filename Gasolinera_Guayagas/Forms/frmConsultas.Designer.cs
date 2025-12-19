namespace Gasolinera_Guayagas
{
    partial class frmConsultas
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvVentas;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.TextBox txtFiltroCliente;
        private System.Windows.Forms.TextBox txtFiltroEmpleado;
        private System.Windows.Forms.TextBox txtFiltroCombustible;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Button btnLimpiarFiltros;
        private System.Windows.Forms.Button btnExportarExcel;
        private System.Windows.Forms.Button btnDetalleVenta;
        private System.Windows.Forms.Label lblTotalVentas;
        private System.Windows.Forms.Label lblTotalMonto;
        private System.Windows.Forms.Label lblTotalIVA;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Panel panelListado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvVentas = new System.Windows.Forms.DataGridView();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.txtFiltroCliente = new System.Windows.Forms.TextBox();
            this.txtFiltroEmpleado = new System.Windows.Forms.TextBox();
            this.txtFiltroCombustible = new System.Windows.Forms.TextBox();
            this.btnFiltrar = new System.Windows.Forms.Button();
            this.btnLimpiarFiltros = new System.Windows.Forms.Button();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.btnDetalleVenta = new System.Windows.Forms.Button();
            this.lblTotalVentas = new System.Windows.Forms.Label();
            this.lblTotalMonto = new System.Windows.Forms.Label();
            this.lblTotalIVA = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.panelListado = new System.Windows.Forms.Panel();

            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).BeginInit();
            this.panelFiltros.SuspendLayout();
            this.panelListado.SuspendLayout();
            this.SuspendLayout();

            // ===================== TÍTULO =====================
            this.lblTitulo.Text = "CONSULTAS DE VENTAS";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(0, 74, 173);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Size = new System.Drawing.Size(400, 35);

            // ===================== PANEL FILTROS =====================
            this.panelFiltros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelFiltros.Location = new System.Drawing.Point(20, 60);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 120);

            // Desde
            this.dtpDesde.Location = new System.Drawing.Point(20, 20);
            this.dtpDesde.Size = new System.Drawing.Size(200, 25);

            // Hasta
            this.dtpHasta.Location = new System.Drawing.Point(240, 20);
            this.dtpHasta.Size = new System.Drawing.Size(200, 25);

            // Cliente
            this.txtFiltroCliente.PlaceholderText = "Cédula / Placa / Cliente";
            this.txtFiltroCliente.Location = new System.Drawing.Point(460, 20);
            this.txtFiltroCliente.Size = new System.Drawing.Size(200, 25);

            // Empleado
            this.txtFiltroEmpleado.PlaceholderText = "Empleado";
            this.txtFiltroEmpleado.Location = new System.Drawing.Point(680, 20);
            this.txtFiltroEmpleado.Size = new System.Drawing.Size(180, 25);

            // Combustible
            this.txtFiltroCombustible.PlaceholderText = "Combustible";
            this.txtFiltroCombustible.Location = new System.Drawing.Point(880, 20);
            this.txtFiltroCombustible.Size = new System.Drawing.Size(180, 25);

            // Botón Filtrar
            this.btnFiltrar.Text = "🔍 FILTRAR";
            this.btnFiltrar.Location = new System.Drawing.Point(20, 60);
            this.btnFiltrar.Size = new System.Drawing.Size(150, 35);
            this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);

            // Botón Limpiar
            this.btnLimpiarFiltros.Text = "🧹 LIMPIAR";
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(190, 60);
            this.btnLimpiarFiltros.Size = new System.Drawing.Size(150, 35);
            this.btnLimpiarFiltros.Click += new System.EventHandler(this.btnLimpiarFiltros_Click);

            // Botón Exportar
            this.btnExportarExcel.Text = "📤 EXPORTAR";
            this.btnExportarExcel.Location = new System.Drawing.Point(360, 60);
            this.btnExportarExcel.Size = new System.Drawing.Size(150, 35);
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);

            // Botón Detalle
            this.btnDetalleVenta.Text = "📄 VER DETALLE";
            this.btnDetalleVenta.Location = new System.Drawing.Point(530, 60);
            this.btnDetalleVenta.Size = new System.Drawing.Size(170, 35);
            this.btnDetalleVenta.Click += new System.EventHandler(this.btnDetalleVenta_Click);

            this.panelFiltros.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                dtpDesde, dtpHasta,
                txtFiltroCliente, txtFiltroEmpleado, txtFiltroCombustible,
                btnFiltrar, btnLimpiarFiltros, btnExportarExcel, btnDetalleVenta
            });

            // ===================== PANEL LISTADO =====================
            this.panelListado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelListado.Location = new System.Drawing.Point(20, 200);
            this.panelListado.Size = new System.Drawing.Size(1100, 520);

            // DataGridView Ventas
            this.dgvVentas.Location = new System.Drawing.Point(15, 15);
            this.dgvVentas.Size = new System.Drawing.Size(1070, 430);
            this.dgvVentas.AllowUserToAddRows = false;
            this.dgvVentas.ReadOnly = true;
            this.dgvVentas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvVentas.Columns.Add("colId", "ID");
            this.dgvVentas.Columns.Add("colFecha", "FECHA");
            this.dgvVentas.Columns.Add("colCedula", "CÉDULA");
            this.dgvVentas.Columns.Add("colCliente", "CLIENTE");
            this.dgvVentas.Columns.Add("colPlaca", "PLACA");
            this.dgvVentas.Columns.Add("colCombustible", "COMBUSTIBLE");
            this.dgvVentas.Columns.Add("colGalones", "GALONES");
            this.dgvVentas.Columns.Add("colSubtotal", "SUBTOTAL");
            this.dgvVentas.Columns.Add("colIVA", "IVA");
            this.dgvVentas.Columns.Add("colTotal", "TOTAL");
            this.dgvVentas.Columns.Add("colEmpleado", "EMPLEADO");
            this.dgvVentas.Columns.Add("colProductos", "PRODUCTOS");

            // Totales
            this.lblTotalVentas.Location = new System.Drawing.Point(15, 455);
            this.lblTotalVentas.Size = new System.Drawing.Size(200, 25);
            this.lblTotalVentas.Text = "Total Ventas: 0";

            this.lblTotalMonto.Location = new System.Drawing.Point(230, 455);
            this.lblTotalMonto.Size = new System.Drawing.Size(250, 25);
            this.lblTotalMonto.Text = "Monto Total: $0.00";

            this.lblTotalIVA.Location = new System.Drawing.Point(500, 455);
            this.lblTotalIVA.Size = new System.Drawing.Size(250, 25);
            this.lblTotalIVA.Text = "IVA Total: $0.00";

            this.panelListado.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                dgvVentas, lblTotalVentas, lblTotalMonto, lblTotalIVA
            });

            // ===================== FORM =====================
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 750);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelListado);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consultas de Ventas - GuayaGas";

            ((System.ComponentModel.ISupportInitialize)(this.dgvVentas)).EndInit();
            this.panelFiltros.ResumeLayout(false);
            this.panelListado.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}

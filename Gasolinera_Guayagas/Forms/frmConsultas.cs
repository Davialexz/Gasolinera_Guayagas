using Gasolinera_Guayagas.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace Gasolinera_Guayagas
{
    public partial class frmConsultas : Form
    {
        public frmConsultas()
        {
            InitializeComponent();
            CargarVentas();
        }

        // ================================
        // CARGAR VENTAS
        // ================================
        private void CargarVentas()
        {
            using var db = new DatabaseContext();

            var ventas = db.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Empleado)
                .Include(v => v.Combustible)
                .Include(v => v.VentaProductosAdicionales)
                    .ThenInclude(vp => vp.ProductoAdicional)
                .OrderByDescending(v => v.FechaVenta)
                .ToList();

            LlenarGrid(ventas);
        }

        // ================================
        // LLENAR GRID
        // ================================
        private void LlenarGrid(System.Collections.Generic.List<Venta> ventas)
        {
            dgvVentas.Rows.Clear();

            foreach (var v in ventas)
            {
                string productos = string.Join(", ",
                    v.VentaProductosAdicionales
                        .Select(p => $"{p.ProductoAdicional.Nombre} x{p.Cantidad}")
                );

                decimal subtotalComb = v.Galones * v.Combustible.PrecioGalon;
                decimal subtotalProd = v.VentaProductosAdicionales.Sum(p => p.Subtotal);
                decimal subtotal = subtotalComb + subtotalProd;
                decimal iva = v.Total - subtotal;

                dgvVentas.Rows.Add(
                    v.VentaId,
                    v.FechaVenta.ToString("dd/MM/yyyy HH:mm"),
                    v.Cliente.Cedula,
                    $"{v.Cliente.Nombres} {v.Cliente.Apellidos}",
                    v.Cliente.Placa,
                    v.Combustible.Tipo,
                    v.Galones.ToString("F2"),
                    subtotal.ToString("C2"),
                    iva.ToString("C2"),
                    v.Total.ToString("C2"),
                    $"{v.Empleado.Nombres} {v.Empleado.Apellidos}",
                    productos
                );
            }

            lblTotalVentas.Text = $"Total Ventas: {ventas.Count}";
            lblTotalMonto.Text = $"Monto Total: {ventas.Sum(v => v.Total):C2}";
            lblTotalIVA.Text = $"IVA Total: {ventas.Sum(v =>
            {
                decimal sc = v.Galones * v.Combustible.PrecioGalon;
                decimal sp = v.VentaProductosAdicionales.Sum(p => p.Subtotal);
                return v.Total - (sc + sp);
            }):C2}";
        }

        // ================================
        // FILTRAR
        // ================================
        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            using var db = new DatabaseContext();

            var query = db.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Empleado)
                .Include(v => v.Combustible)
                .Include(v => v.VentaProductosAdicionales)
                    .ThenInclude(vp => vp.ProductoAdicional)
                .Where(v =>
                    v.FechaVenta.Date >= dtpDesde.Value.Date &&
                    v.FechaVenta.Date <= dtpHasta.Value.Date
                );

            if (!string.IsNullOrWhiteSpace(txtFiltroCliente.Text))
                query = query.Where(v =>
                    v.Cliente.Cedula.Contains(txtFiltroCliente.Text) ||
                    v.Cliente.Placa.Contains(txtFiltroCliente.Text) ||
                    v.Cliente.Nombres.Contains(txtFiltroCliente.Text)
                );

            if (!string.IsNullOrWhiteSpace(txtFiltroEmpleado.Text))
                query = query.Where(v =>
                    v.Empleado.Nombres.Contains(txtFiltroEmpleado.Text)
                );

            if (!string.IsNullOrWhiteSpace(txtFiltroCombustible.Text))
                query = query.Where(v =>
                    v.Combustible.Tipo.Contains(txtFiltroCombustible.Text)
                );

            LlenarGrid(query.ToList());
        }

        // ================================
        // LIMPIAR
        // ================================
        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            txtFiltroCliente.Clear();
            txtFiltroEmpleado.Clear();
            txtFiltroCombustible.Clear();
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;
            CargarVentas();
        }

        // ================================
        // EXPORTAR A EXCEL (RESTABLECIDO)
        // ================================
        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            if (dgvVentas.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"Ventas_GuayaGas_{DateTime.Now:yyyyMMddHHmmss}.xlsx"
            };

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Ventas");

            // Encabezados
            for (int i = 0; i < dgvVentas.Columns.Count; i++)
            {
                ws.Cell(1, i + 1).Value = dgvVentas.Columns[i].HeaderText;
                ws.Cell(1, i + 1).Style.Font.Bold = true;
            }

            // Datos
            for (int r = 0; r < dgvVentas.Rows.Count; r++)
            {
                for (int c = 0; c < dgvVentas.Columns.Count; c++)
                {
                    ws.Cell(r + 2, c + 1).Value =
                        dgvVentas.Rows[r].Cells[c].Value?.ToString();
                }
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(sfd.FileName);

            MessageBox.Show(
                "Exportación a Excel completada correctamente.",
                "Éxito",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // ================================
        // VER DETALLE
        // ================================
        private void btnDetalleVenta_Click(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una venta.");
                return;
            }

            int ventaId = Convert.ToInt32(
                dgvVentas.SelectedRows[0].Cells["colId"].Value
            );

            using var db = new DatabaseContext();

            var v = db.Ventas
                .Include(x => x.Cliente)
                .Include(x => x.Empleado)
                .Include(x => x.Combustible)
                .Include(x => x.VentaProductosAdicionales)
                    .ThenInclude(p => p.ProductoAdicional)
                .FirstOrDefault(x => x.VentaId == ventaId);

            if (v == null) return;

            decimal sc = v.Galones * v.Combustible.PrecioGalon;
            decimal sp = v.VentaProductosAdicionales.Sum(p => p.Subtotal);
            decimal iva = v.Total - (sc + sp);

            var sb = new StringBuilder();

            sb.AppendLine($"🧾 VENTA #{v.VentaId}");
            sb.AppendLine($"Fecha: {v.FechaVenta:dd/MM/yyyy HH:mm}");
            sb.AppendLine();
            sb.AppendLine($"Cliente: {v.Cliente.Nombres} {v.Cliente.Apellidos}");
            sb.AppendLine($"Cédula: {v.Cliente.Cedula}");
            sb.AppendLine($"Placa: {v.Cliente.Placa}");
            sb.AppendLine();
            sb.AppendLine($"Combustible: {v.Combustible.Tipo}");
            sb.AppendLine($"Galones: {v.Galones:F2}");
            sb.AppendLine($"Subtotal Combustible: {sc:C2}");
            sb.AppendLine();
            sb.AppendLine("Productos:");

            if (!v.VentaProductosAdicionales.Any())
                sb.AppendLine("— Ninguno");
            else
            {
                foreach (var p in v.VentaProductosAdicionales)
                    sb.AppendLine($"{p.ProductoAdicional.Nombre} x{p.Cantidad} → {p.Subtotal:C2}");
            }

            sb.AppendLine();
            sb.AppendLine($"Subtotal Productos: {sp:C2}");
            sb.AppendLine($"IVA: {iva:C2}");
            sb.AppendLine($"TOTAL: {v.Total:C2}");
            sb.AppendLine();
            sb.AppendLine($"Empleado: {v.Empleado.Nombres} {v.Empleado.Apellidos}");

            MessageBox.Show(sb.ToString(), "Detalle de la Venta");
        }
    }
}

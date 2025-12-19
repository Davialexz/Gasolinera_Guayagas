using Gasolinera_Guayagas.Models;
using Gasolinera_Guayagas.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gasolinera_Guayagas
{
    public partial class frmVenta : Form
    {
        private readonly DatabaseContext db = new();

        private Cliente? clienteActual;
        private Combustible? combustibleActual;

        private decimal porcentajeIVA = 0.12m;

        // ProductoId -> Cantidad
        private readonly Dictionary<int, int> productosSeleccionados = new();

        public frmVenta()
        {
            InitializeComponent();
            CargarCombustibles();
            CargarProductos();
            CalcularTotales();
        }

        // ================= CLIENTE =================
        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            clienteActual = db.Clientes.FirstOrDefault(c =>
                c.Cedula == txtCedula.Text.Trim() ||
                c.Placa == txtPlaca.Text.Trim());

            if (clienteActual == null)
            {
                MessageBox.Show("Cliente no encontrado");
                return;
            }

            lblNombreCliente.Text = $"{clienteActual.Nombres} {clienteActual.Apellidos}";
            lblInfoCelular.Text = $"Celular: {clienteActual.Celular}";
            lblInfoVehiculo.Text = $"Vehículo: {clienteActual.Placa}";
        }

        // ================= COMBUSTIBLE =================
        private void CargarCombustibles()
        {
            cmbCombustible.DataSource = db.Combustibles
                .Where(c => c.Activo && c.ExistenciaGalones > 0)
                .ToList();

            cmbCombustible.DisplayMember = "Tipo";
            cmbCombustible.SelectedIndex = -1;
        }

        private void cmbCombustible_SelectedIndexChanged(object sender, EventArgs e)
        {
            combustibleActual = cmbCombustible.SelectedItem as Combustible;
            CalcularTotales();
        }

        private void txtGalones_TextChanged(object sender, EventArgs e)
        {
            CalcularTotales();
        }

        // ================= PRODUCTOS =================
        private void CargarProductos()
        {
            lstProductos.DataSource = db.ProductosAdicionales
                .Where(p => p.Activo)
                .ToList();

            lstProductos.DisplayMember = "Nombre";
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (lstProductos.SelectedItem is not ProductoAdicional p)
                return;

            if (!productosSeleccionados.ContainsKey(p.ProductoAdicionalId))
                productosSeleccionados[p.ProductoAdicionalId] = 0;

            productosSeleccionados[p.ProductoAdicionalId]++;
            ActualizarGridProductos();
            CalcularTotales();
        }

        private void btnQuitarProducto_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
                return;

            int id = Convert.ToInt32(dgvProductos.SelectedRows[0].Cells[0].Value);

            productosSeleccionados[id]--;

            if (productosSeleccionados[id] <= 0)
                productosSeleccionados.Remove(id);

            ActualizarGridProductos();
            CalcularTotales();
        }

        private void ActualizarGridProductos()
        {
            dgvProductos.Rows.Clear();

            foreach (var item in productosSeleccionados)
            {
                var prod = db.ProductosAdicionales.Find(item.Key)!;

                dgvProductos.Rows.Add(
                    prod.ProductoAdicionalId,
                    prod.Nombre,
                    item.Value,
                    (prod.Precio * item.Value).ToString("C2")
                );
            }
        }

        // ================= TOTALES =================
        private void CalcularTotales()
        {
            decimal subComb = 0;
            decimal subProd = 0;

            if (combustibleActual != null &&
                decimal.TryParse(txtGalones.Text, out decimal gal))
            {
                subComb = gal * combustibleActual.PrecioGalon;
            }

            foreach (var item in productosSeleccionados)
            {
                var p = db.ProductosAdicionales.Find(item.Key)!;
                subProd += p.Precio * item.Value;
            }

            decimal subtotal = subComb + subProd;
            decimal iva = subtotal * porcentajeIVA;
            decimal total = subtotal + iva;

            lblValorSubComb.Text = subComb.ToString("C2");
            lblValorSubProd.Text = subProd.ToString("C2");
            lblValorSubtotal.Text = subtotal.ToString("C2");
            lblValorIva.Text = iva.ToString("C2");
            lblValorTotal.Text = total.ToString("C2");
        }

        private void btnConfigurarIVA_Click(object sender, EventArgs e)
        {
            string val = Microsoft.VisualBasic.Interaction.InputBox(
                "Ingrese IVA (%)",
                "IVA",
                (porcentajeIVA * 100).ToString());

            if (decimal.TryParse(val, out decimal p))
            {
                porcentajeIVA = p / 100;
                CalcularTotales();
            }
        }

        // ================= CONFIRMAR VENTA =================
        private async void btnConfirmarVenta_Click(object sender, EventArgs e)
        {
            if (clienteActual == null || combustibleActual == null)
            {
                MessageBox.Show("Datos incompletos");
                return;
            }

            // ✅ frmMetodoPago está en Gasolinera_Guayagas
            using var frmPago = new frmMetodoPago();
            if (frmPago.ShowDialog() != DialogResult.OK)
                return;

            string metodoPago = frmPago.MetodoPagoSeleccionado;

            await AnimarSurtidor();

            decimal gal = decimal.Parse(txtGalones.Text);
            decimal total = decimal.Parse(lblValorTotal.Text.Replace("$", ""));

            var venta = new Venta
            {
                ClienteId = clienteActual.ClienteId,
                EmpleadoId = SesionActual.Empleado!.EmpleadoId,
                CombustibleId = combustibleActual.CombustibleId,
                Galones = gal,
                Total = total,
                FechaVenta = DateTime.Now
            };

            db.Ventas.Add(venta);
            await db.SaveChangesAsync();

            combustibleActual.ExistenciaGalones -= gal;

            foreach (var item in productosSeleccionados)
            {
                var prod = db.ProductosAdicionales.Find(item.Key)!;

                db.VentaProductosAdicionales.Add(new VentaProductoAdicional
                {
                    VentaId = venta.VentaId,
                    ProductoAdicionalId = prod.ProductoAdicionalId,
                    Cantidad = item.Value,
                    PrecioUnitario = prod.Precio
                });
            }

            await db.SaveChangesAsync();

            // ================= FACTURA + EMAIL =================
            string pdfFactura = FacturaService.GenerarFacturaPDF(
                venta,
                clienteActual,
                combustibleActual,
                SesionActual.Empleado!,
                metodoPago,
                porcentajeIVA
            );

            string pdfSticker = StickerService.GenerarStickerCliente(
                clienteActual.Nombres.Split(' ')[0]
            );

            string html = HtmlVentaBuilder.GenerarHtmlVenta(
                venta,
                clienteActual,
                SesionActual.Empleado!,
                combustibleActual,
                porcentajeIVA
            );

            if (!string.IsNullOrWhiteSpace(clienteActual.Email))
            {
                EmailService.EnviarCorreo(
                    clienteActual.Email,
                    "Factura GuayaGas",
                    html,
                    pdfFactura,
                    pdfSticker
                );
            }

            MessageBox.Show("✅ Venta completada correctamente");
            Close();
        }

        // ================= SURTIDOR =================
        private async Task AnimarSurtidor()
        {
            pbSurtidor.Visible = true;
            pbSurtidor.Value = 0;

            for (int i = 0; i <= 100; i += 4)
            {
                pbSurtidor.Value = i;
                lblEstadoSurtidor.Text = $"Surtiendo... {i}%";
                await Task.Delay(30);
            }

            pbSurtidor.Visible = false;
            lblEstadoSurtidor.Text = "Despacho completado";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

using System;
using System.IO;
using System.Linq;
using Gasolinera_Guayagas.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Gasolinera_Guayagas.Services
{
    public static class FacturaService
    {
        static FacturaService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public static string GenerarFacturaPDF(
            Venta venta,
            Cliente cliente,
            Combustible combustible,
            Empleado empleado,
            string metodoPago,
            decimal porcentajeIVA)
        {
            using var db = new DatabaseContext();

            var productos = db.VentaProductosAdicionales
                .Where(v => v.VentaId == venta.VentaId)
                .Select(v => new
                {
                    v.ProductoAdicional.Nombre,
                    v.Cantidad,
                    v.PrecioUnitario,
                    Subtotal = v.Cantidad * v.PrecioUnitario
                })
                .ToList();

            decimal subtotalProductos = productos.Sum(p => p.Subtotal);
            decimal subtotalCombustible = venta.Galones * combustible.PrecioGalon;
            decimal subtotal = subtotalCombustible + subtotalProductos;
            decimal iva = subtotal * porcentajeIVA;
            decimal total = subtotal + iva;

            string carpeta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "FacturasGuayaGas");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            string ruta = Path.Combine(
                carpeta,
                $"Factura_{venta.VentaId}_{DateTime.Now:yyyyMMddHHmmss}.pdf");

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(35);

                    // ===== ENCABEZADO =====
                    page.Header().Column(col =>
                    {
                        col.Item().Text("GUAYAGAS")
                            .FontSize(22)
                            .Bold()
                            .FontColor(Colors.Blue.Darken3)
                            .AlignCenter();

                        col.Item().Text("FACTURA DE VENTA")
                            .FontSize(14)
                            .AlignCenter();

                        col.Item().LineHorizontal(1);
                    });

                    // ===== CONTENIDO =====
                    page.Content().PaddingVertical(15).Column(col =>
                    {
                        col.Spacing(8);

                        col.Item().Text($"Factura N°: {venta.VentaId}");
                        col.Item().Text($"Fecha: {venta.FechaVenta:dd/MM/yyyy HH:mm}");
                        col.Item().Text($"Empleado: {empleado.Nombres} {empleado.Apellidos}");
                        col.Item().Text($"Método de Pago: {metodoPago}");

                        col.Item().LineHorizontal(1);

                        // ===== CLIENTE =====
                        col.Item().Text("DATOS DEL CLIENTE").Bold();
                        col.Item().Text($"Nombre: {cliente.Nombres} {cliente.Apellidos}");
                        col.Item().Text($"Cédula: {cliente.Cedula}");
                        col.Item().Text($"Placa: {cliente.Placa}");

                        col.Item().LineHorizontal(1);

                        // ===== COMBUSTIBLE =====
                        col.Item().Text("DETALLE COMBUSTIBLE").Bold();

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn();
                                c.ConstantColumn(80);
                                c.ConstantColumn(80);
                                c.ConstantColumn(80);
                            });

                            table.Header(h =>
                            {
                                h.Cell().Text("Descripción").Bold();
                                h.Cell().AlignRight().Text("Cant.");
                                h.Cell().AlignRight().Text("Precio");
                                h.Cell().AlignRight().Text("Subtotal");
                            });

                            table.Cell().Text(combustible.Tipo);
                            table.Cell().AlignRight().Text($"{venta.Galones:F2}");
                            table.Cell().AlignRight().Text($"${combustible.PrecioGalon:F2}");
                            table.Cell().AlignRight().Text($"${subtotalCombustible:F2}");
                        });

                        // ===== PRODUCTOS ADICIONALES =====
                        if (productos.Any())
                        {
                            col.Item().PaddingTop(10).Text("PRODUCTOS ADICIONALES").Bold();

                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.RelativeColumn();
                                    c.ConstantColumn(80);
                                    c.ConstantColumn(80);
                                    c.ConstantColumn(80);
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Text("Producto").Bold();
                                    h.Cell().AlignRight().Text("Cant.");
                                    h.Cell().AlignRight().Text("Precio");
                                    h.Cell().AlignRight().Text("Subtotal");
                                });

                                foreach (var p in productos)
                                {
                                    table.Cell().Text(p.Nombre);
                                    table.Cell().AlignRight().Text(p.Cantidad.ToString());
                                    table.Cell().AlignRight().Text($"${p.PrecioUnitario:F2}");
                                    table.Cell().AlignRight().Text($"${p.Subtotal:F2}");
                                }
                            });
                        }

                        col.Item().LineHorizontal(1);

                        // ===== TOTALES =====
                        col.Item().AlignRight().Column(t =>
                        {
                            t.Item().Text($"Subtotal: ${subtotal:F2}");
                            t.Item().Text($"IVA ({porcentajeIVA * 100:F0}%): ${iva:F2}");
                            t.Item().Text($"TOTAL: ${total:F2}")
                                .FontSize(14)
                                .Bold()
                                .FontColor(Colors.Green.Darken2);
                        });
                    });

                    // ===== PIE =====
                    page.Footer().AlignCenter().Text(txt =>
                    {
                        txt.Span("Gracias por su compra • ");
                        txt.Span("GUAYAGAS").Bold();
                    });
                });
            }).GeneratePdf(ruta);

            return ruta;
        }
    }
}

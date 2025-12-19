using System;
using System.Linq;
using System.Text;
using Gasolinera_Guayagas.Models;

namespace Gasolinera_Guayagas.Services
{
    public static class HtmlVentaBuilder
    {
        public static string GenerarHtmlVenta(
            Venta venta,
            Cliente cliente,
            Empleado empleado,
            Combustible combustible,
            decimal porcentajeIVA
        )
        {
            decimal subtotalCombustible = venta.Galones * combustible.PrecioGalon;
            decimal subtotalProductos = venta.VentaProductosAdicionales.Sum(p => p.Subtotal);
            decimal subtotal = subtotalCombustible + subtotalProductos;
            decimal iva = venta.Total - subtotal;
            decimal porcentajeMostrar = porcentajeIVA * 100;

            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='es'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='UTF-8'>");
            sb.AppendLine("<title>Factura GuayaGas</title>");
            sb.AppendLine("<style>");
            sb.AppendLine(@"
                body {
                    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
                    background-color: #f4f6f8;
                    color: #333;
                }
                .container {
                    max-width: 850px;
                    margin: auto;
                    background: #ffffff;
                    padding: 25px;
                    border-radius: 8px;
                    box-shadow: 0 4px 15px rgba(0,0,0,0.1);
                }
                .header {
                    background: linear-gradient(90deg, #004aad, #0d6efd);
                    color: white;
                    padding: 20px;
                    border-radius: 6px;
                    text-align: center;
                }
                h2 {
                    color: #004aad;
                    margin-bottom: 10px;
                }
                table {
                    width: 100%;
                    border-collapse: collapse;
                    margin-top: 10px;
                }
                th {
                    background-color: #004aad;
                    color: white;
                    padding: 10px;
                }
                td {
                    padding: 10px;
                    border-bottom: 1px solid #ddd;
                }
                .total {
                    font-size: 26px;
                    color: #198754;
                    text-align: right;
                    margin-top: 20px;
                    font-weight: bold;
                }
                .box {
                    background: #f1f3f5;
                    padding: 15px;
                    border-radius: 6px;
                    margin-top: 15px;
                }
                .blessing {
                    background: #e9ecef;
                    margin-top: 30px;
                    padding: 20px;
                    border-radius: 6px;
                    text-align: center;
                    font-style: italic;
                    color: #495057;
                }
                .footer {
                    text-align: center;
                    margin-top: 30px;
                    font-size: 13px;
                    color: #6c757d;
                }
            ");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");

            sb.AppendLine("<div class='container'>");

            sb.AppendLine("<div class='header'>");
            sb.AppendLine("<h1>⛽ GUAYAGAS</h1>");
            sb.AppendLine("<p>Servicio de Combustibles</p>");
            sb.AppendLine($"<h3>Factura #{venta.VentaId}</h3>");
            sb.AppendLine($"<p>{venta.FechaVenta:dd/MM/yyyy HH:mm}</p>");
            sb.AppendLine("</div>");

            sb.AppendLine("<h2>👤 Cliente</h2>");
            sb.AppendLine("<div class='box'>");
            sb.AppendLine($"<p><strong>Nombre:</strong> {cliente.Nombres} {cliente.Apellidos}</p>");
            sb.AppendLine($"<p><strong>Cédula:</strong> {cliente.Cedula}</p>");
            sb.AppendLine($"<p><strong>Vehículo:</strong> {cliente.TipoVehiculo} - {cliente.Placa}</p>");
            sb.AppendLine("</div>");

            sb.AppendLine("<h2>⛽ Detalle de la Venta</h2>");
            sb.AppendLine("<table>");
            sb.AppendLine("<tr><th>Descripción</th><th>Cantidad</th><th>Precio</th><th>Subtotal</th></tr>");
            sb.AppendLine($"<tr><td>{combustible.Tipo}</td><td>{venta.Galones:F2} gal</td><td>${combustible.PrecioGalon:F2}</td><td>${subtotalCombustible:F2}</td></tr>");

            foreach (var p in venta.VentaProductosAdicionales)
            {
                sb.AppendLine($"<tr><td>{p.ProductoAdicional.Nombre}</td><td>{p.Cantidad}</td><td>${p.PrecioUnitario:F2}</td><td>${p.Subtotal:F2}</td></tr>");
            }

            sb.AppendLine("</table>");

            sb.AppendLine("<h2>🧾 Resumen</h2>");
            sb.AppendLine("<table>");
            sb.AppendLine($"<tr><td>Subtotal</td><td>${subtotal:F2}</td></tr>");
            sb.AppendLine($"<tr><td>IVA ({porcentajeMostrar}%)</td><td>${iva:F2}</td></tr>");
            sb.AppendLine($"<tr><td><strong>Total</strong></td><td><strong>${venta.Total:F2}</strong></td></tr>");
            sb.AppendLine("</table>");

            sb.AppendLine($"<div class='total'>💵 TOTAL: ${venta.Total:F2}</div>");

            sb.AppendLine("<div class='box'>");
            sb.AppendLine($"<p><strong>Atendido por:</strong> {empleado.Nombres} {empleado.Apellidos}</p>");
            sb.AppendLine("</div>");

            // 🌟 MENSAJE BONITO RESTAURADO
            sb.AppendLine("<div class='blessing'>");
            sb.AppendLine("<h3>🙏 ¡Dios le bendiga!</h3>");
            sb.AppendLine("<p>Agradecemos su preferencia y confianza en GuayaGas.</p>");
            sb.AppendLine("<p>Esperamos servirle nuevamente muy pronto.</p>");
            sb.AppendLine("<p>Que Dios derrame bendiciones sobre usted y su familia.</p>");
            sb.AppendLine("</div>");

            sb.AppendLine("<div class='footer'>");
            sb.AppendLine($"© {DateTime.Now.Year} GuayaGas - Todos los derechos reservados<br>");
            sb.AppendLine("Guayaquil - Ecuador");
            sb.AppendLine("</div>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            return sb.ToString();
        }
    }
}

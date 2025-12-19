using System.Net;
using System.Net.Mail;

namespace Gasolinera_Guayagas.Services
{
    public static class EmailService
    {
        private static readonly string emailRemitente = "guayagas.facturas@gmail.com";
        private static readonly string password = "ztqt yxix zqxw anyx";
        private static readonly string smtpServer = "smtp.gmail.com";
        private static readonly int puerto = 587;

        public static void EnviarCorreo(
            string destinatario,
            string asunto,
            string htmlBody,
            string pdfFactura,
            string pdfSticker)
        {
            var mensaje = new MailMessage
            {
                From = new MailAddress(emailRemitente, "GuayaGas Facturación"),
                Subject = asunto,
                Body = htmlBody,
                IsBodyHtml = true
            };

            mensaje.To.Add(destinatario);

            if (!string.IsNullOrEmpty(pdfFactura))
                mensaje.Attachments.Add(new Attachment(pdfFactura));

            if (!string.IsNullOrEmpty(pdfSticker))
                mensaje.Attachments.Add(new Attachment(pdfSticker));

            using var smtp = new SmtpClient(smtpServer, puerto)
            {
                Credentials = new NetworkCredential(emailRemitente, password),
                EnableSsl = true
            };

            smtp.Send(mensaje);
        }
    }
}

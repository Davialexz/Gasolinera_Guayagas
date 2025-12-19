using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.IO;
using System.Linq;

namespace Gasolinera_Guayagas.Services
{
    public static class StickerService
    {
        static StickerService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public static string GenerarStickerCliente(string nombreCompleto)
        {
            string primerNombre = nombreCompleto
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault() ?? "Cliente";

            string ruta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                $"Sticker_{primerNombre}.pdf");

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A6);
                    page.Margin(15);
                    page.Background(Colors.Indigo.Darken3);

                    page.Content()
                        .AlignCenter()
                        .AlignMiddle()
                        .Column(col =>
                        {
                            col.Spacing(12);

                            col.Item().Text(primerNombre)
                                .FontSize(32)
                                .Bold()
                                .FontColor(Colors.White);

                            col.Item().Text("le pone")
                                .FontSize(16)
                                .FontColor(Colors.Grey.Lighten3);

                            col.Item().Text("GUAYAGAS")
                                .FontSize(28)
                                .Bold()
                                .FontColor(Colors.Yellow.Lighten2);
                        });
                });
            }).GeneratePdf(ruta);

            return ruta;
        }
    }
}

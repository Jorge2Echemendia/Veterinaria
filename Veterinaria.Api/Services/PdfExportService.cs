using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Veterinaria.Application.DTOs.Consulta;
using Veterinaria.Application.DTOs.HistorialMedico;
using Veterinaria.Application.DTOs.Mascota;

namespace Veterinaria.API.Services;

public class PdfExportService
{
    public byte[] GenerarHistorialMedico(MascotaDto mascota, IEnumerable<ConsultaDto> consultas, IEnumerable<HistorialMedicoDto> archivos)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().Text("Historial Médico").Bold().FontSize(20).FontColor(Colors.Blue.Darken3);
                    col.Item().PaddingTop(5).Text($"Mascota: {mascota.Nombre}").Bold().FontSize(14);
                    col.Item().Text($"Especie: {mascota.EspecieNombre} | Raza: {mascota.Raza} | Sexo: {mascota.Sexo} | Edad: {mascota.Edad} años");
                    col.Item().Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}").FontColor(Colors.Grey.Medium);
                    col.Item().PaddingTop(10).LineHorizontal(1);
                });

                page.Content().PaddingTop(15).Column(col =>
                {
                    if (consultas.Any())
                    {
                        col.Item().Text("Consultas Realizadas").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
                        col.Item().PaddingTop(5);

                        foreach (var c in consultas)
                        {
                            col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(card =>
                            {
                                card.Item().Text($"{c.Fecha:dd/MM/yyyy} - {c.TipoConsultaNombre}").Bold().FontSize(11);
                                card.Item().Text($"Motivo: {c.Motivo}");
                                if (!string.IsNullOrEmpty(c.Diagnostico))
                                    card.Item().Text($"Diagnóstico: {c.Diagnostico}");
                                if (!string.IsNullOrEmpty(c.Tratamiento))
                                    card.Item().Text($"Tratamiento: {c.Tratamiento}");
                                if (!string.IsNullOrEmpty(c.Observaciones))
                                    card.Item().Text($"Observaciones: {c.Observaciones}");
                                card.Item().Text($"Veterinario: {c.VeterinarioNombre} | Precio: ${c.Precio:N2}").FontColor(Colors.Grey.Darken1);
                            });
                            col.Item().PaddingTop(5);
                        }
                    }

                    if (archivos.Any())
                    {
                        col.Item().PaddingTop(10).Text("Archivos Adjuntos").Bold().FontSize(14).FontColor(Colors.Blue.Darken2);
                        col.Item().PaddingTop(5);

                        foreach (var a in archivos)
                        {
                            col.Item().Row(row =>
                            {
                                row.AutoItem().Text($"• {a.Tipo}: ");
                                row.AutoItem().Text(a.Descripcion).Italic();
                                row.AutoItem().Text($" ({a.Fecha:dd/MM/yyyy})").FontColor(Colors.Grey.Medium);
                            });
                        }
                    }

                    if (!consultas.Any() && !archivos.Any())
                    {
                        col.Item().PaddingTop(20).Text("No hay registros en el historial médico.").Italic().FontColor(Colors.Grey.Medium);
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Veterinaria - Sistema de Gestión | Página ");
                    x.CurrentPageNumber();
                });
            });
        }).GeneratePdf();
    }
}

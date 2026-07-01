using Microsoft.EntityFrameworkCore;
using ProyectoFinalMesaAyuda.Application.Services;
using ProyectoFinalMesaAyuda.Infrastructure.Data;
using QuestPDF.Elements.Table;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace ProyectoFinalMesaAyuda.Infrastructure.Adapters.Servicios.QuestPdfService;

public class CreateTicketReportService : ITicketReportService
{
    private readonly ProyectoFinalEmpresarialesDbContext _context;

    public CreateTicketReportService(ProyectoFinalEmpresarialesDbContext context)
    {
        _context = context;
    }

    public async Task<byte[]?> GenerarReportePdfAsync(int ticketId)
    {
        var ticket = await _context.tickets
            .Include(t => t.cliente)
            .Include(t => t.tecnico)
            .Include(t => t.seguimientos)
                .ThenInclude(s => s.usuario)
            .FirstOrDefaultAsync(t => t.ticket_id == ticketId);

        if (ticket is null)
            return null;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

                //header
                page.Header().Column(header =>
                {
                    header.Item().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("Mesa de Ayuda")
                                .FontSize(20).Bold().FontColor(Colors.Blue.Darken3);
                            col.Item().Text("Reporte de Ticket")
                                .FontSize(13).FontColor(Colors.Grey.Darken2);
                        });

                        row.ConstantItem(150).AlignRight().Column(col =>
                        {
                            col.Item().Text($"Ticket #{ticket.ticket_id}")
                                .FontSize(16).Bold().FontColor(Colors.Blue.Medium);
                            col.Item().Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                                .FontSize(8).FontColor(Colors.Grey.Medium);
                        });
                    });

                    header.Item().PaddingTop(6).LineHorizontal(2).LineColor(Colors.Blue.Darken3);
                });

                //contenido
                page.Content().PaddingTop(16).Column(content =>
                {
                    //info
                    content.Item().Background(Colors.Blue.Lighten5)
                        .Padding(8)
                        .Text("Información del Ticket")
                        .FontSize(12).Bold().FontColor(Colors.Blue.Darken3);

                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(cols =>
                        {
                            cols.ConstantColumn(120);
                            cols.RelativeColumn();
                            cols.ConstantColumn(120);
                            cols.RelativeColumn();
                        });

                        void AddRow(string label1, string value1, string label2, string value2)
                        {
                            table.Cell().Padding(5).Background(Colors.Grey.Lighten4)
                                .Text(label1).Bold();
                            table.Cell().Padding(5).Text(value1);
                            table.Cell().Padding(5).Background(Colors.Grey.Lighten4)
                                .Text(label2).Bold();
                            table.Cell().Padding(5).Text(value2);
                        }

                        AddRow("ID", $"#{ticket.ticket_id}",
                               "Estado", ticket.estado);

                        AddRow("Prioridad", ticket.prioridad,
                               "Fecha Creación", ticket.fecha_creacion.ToString("dd/MM/yyyy HH:mm"));

                        AddRow("Cliente",
                               $"{ticket.cliente.nombre} {ticket.cliente.apellido}",
                               "Técnico Asignado",
                               ticket.tecnico is not null
                                   ? $"{ticket.tecnico.nombre} {ticket.tecnico.apellido}"
                                   : "Sin asignar");

                        AddRow("Fecha Actualización",
                               ticket.fecha_actualizacion.ToString("dd/MM/yyyy HH:mm"),
                               "Fecha Cierre",
                               ticket.fecha_cierre.HasValue
                                   ? ticket.fecha_cierre.Value.ToString("dd/MM/yyyy HH:mm")
                                   : "Abierto");
                    });

                    // Título y descripción
                    content.Item().PaddingTop(10).Column(col =>
                    {
                        col.Item().Background(Colors.Grey.Lighten4).Padding(5)
                            .Text("Título").Bold();
                        col.Item().Border(1).BorderColor(Colors.Grey.Lighten2)
                            .Padding(8).Text(ticket.titulo);

                        col.Item().PaddingTop(6)
                            .Background(Colors.Grey.Lighten4).Padding(5)
                            .Text("Descripción").Bold();
                        col.Item().Border(1).BorderColor(Colors.Grey.Lighten2)
                            .Padding(8).Text(ticket.descripcion);
                    });

                    //seguimientos
                    content.Item().PaddingTop(20)
                        .Background(Colors.Blue.Lighten5).Padding(8)
                        .Text($"Historial de Seguimientos ({ticket.seguimientos.Count})")
                        .FontSize(12).Bold().FontColor(Colors.Blue.Darken3);

                    if (!ticket.seguimientos.Any())
                    {
                        content.Item().Padding(10)
                            .Text("No hay seguimientos registrados para este ticket.")
                            .Italic().FontColor(Colors.Grey.Medium);
                    }
                    else
                    {
                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.ConstantColumn(30);   // #
                                cols.ConstantColumn(130);  // Fecha
                                cols.ConstantColumn(140);  // Usuario
                                cols.RelativeColumn();     // Comentario
                            });

                            // Encabezados
                            static void HeaderCell(ITableCellContainer cell, string text) =>
                                cell.Background(Colors.Blue.Darken3).Padding(5)
                                    .Text(text).FontColor(Colors.White).Bold();

                            HeaderCell(table.Cell(), "#");
                            HeaderCell(table.Cell(), "Fecha");
                            HeaderCell(table.Cell(), "Usuario");
                            HeaderCell(table.Cell(), "Comentario");

                            // Filas
                            var seguimientosOrdenados = ticket.seguimientos
                                .OrderBy(s => s.fecha_creacion)
                                .ToList();

                            for (int i = 0; i < seguimientosOrdenados.Count; i++)
                            {
                                var seg = seguimientosOrdenados[i];
                                var bg = i % 2 == 0 ? Colors.White : Colors.Grey.Lighten5;

                                table.Cell().Background(bg).Padding(5)
                                    .Text($"{i + 1}").FontColor(Colors.Grey.Darken2);

                                table.Cell().Background(bg).Padding(5)
                                    .Text(seg.fecha_creacion.ToString("dd/MM/yyyy HH:mm"));

                                table.Cell().Background(bg).Padding(5)
                                    .Text($"{seg.usuario.nombre} {seg.usuario.apellido}");

                                table.Cell().Background(bg).Padding(5)
                                    .Text(seg.comentario);
                            }
                        });
                    }
                });

                //footer
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Sistema de Mesa de Ayuda  |  Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }
}
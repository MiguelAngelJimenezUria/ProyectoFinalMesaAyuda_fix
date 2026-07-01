namespace ProyectoFinalMesaAyuda.Application.Services;

public interface ITicketReportService
{
    Task<byte[]?> GenerarReportePdfAsync(int ticketId);
}


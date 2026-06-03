using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Ticket;

public record UpdateTicketCommand(
    int Id,
    string Titulo,
    string Descripcion,
    int ClienteId,
    int? TecnicoId,
    string Estado,
    string Prioridad,
    DateTime? FechaCierre
) : IRequest<bool>;

public class UpdateTicketCommandHandler : IRequestHandler<UpdateTicketCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTicketCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Tickets.GetByIdAsync(request.Id);
        if (entity is null) return false;

        entity.titulo               = request.Titulo;
        entity.descripcion          = request.Descripcion;
        entity.cliente_id           = request.ClienteId;
        entity.tecnico_id           = request.TecnicoId;
        entity.estado               = request.Estado;
        entity.prioridad            = request.Prioridad;
        entity.fecha_actualizacion  = DateTime.UtcNow;
        entity.fecha_cierre         = request.FechaCierre;

        _unitOfWork.Tickets.Update(entity);
        await _unitOfWork.SaveAsync();
        return true;
    }
}


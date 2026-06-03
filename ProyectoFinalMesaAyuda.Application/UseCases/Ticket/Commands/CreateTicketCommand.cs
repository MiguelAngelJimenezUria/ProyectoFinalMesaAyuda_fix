using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Ticket;

public record CreateTicketCommand(
    string Titulo,
    string Descripcion,
    int ClienteId,
    int? TecnicoId,
    string Estado,
    string Prioridad
) : IRequest<ticket>;

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, ticket>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateTicketCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ticket> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var entity = new ticket
        {
            titulo              = request.Titulo,
            descripcion         = request.Descripcion,
            cliente_id          = request.ClienteId,
            tecnico_id          = request.TecnicoId,
            estado              = request.Estado,
            prioridad           = request.Prioridad,
            fecha_creacion      = DateTime.UtcNow,
            fecha_actualizacion = DateTime.UtcNow
        };

        await _unitOfWork.Tickets.AddAsync(entity);
        await _unitOfWork.SaveAsync();
        return entity;
    }
}


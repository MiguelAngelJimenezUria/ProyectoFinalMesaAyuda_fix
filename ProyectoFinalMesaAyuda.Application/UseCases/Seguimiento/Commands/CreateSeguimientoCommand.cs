using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Seguimiento;

public record CreateSeguimientoCommand(
    int TicketId,
    int UsuarioId,
    string Comentario
) : IRequest<seguimiento>;

public class CreateSeguimientoCommandHandler : IRequestHandler<CreateSeguimientoCommand, seguimiento>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateSeguimientoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<seguimiento> Handle(CreateSeguimientoCommand request, CancellationToken cancellationToken)
    {
        var entity = new seguimiento
        {
            ticket_id      = request.TicketId,
            usuario_id     = request.UsuarioId,
            comentario     = request.Comentario,
            fecha_creacion = DateTime.UtcNow
        };

        await _unitOfWork.Seguimientos.AddAsync(entity);
        await _unitOfWork.SaveAsync();
        return entity;
    }
}


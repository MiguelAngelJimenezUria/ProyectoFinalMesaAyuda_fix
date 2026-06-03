using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Seguimiento;

public record UpdateSeguimientoCommand(
    int Id,
    int TicketId,
    int UsuarioId,
    string Comentario
) : IRequest<bool>;

public class UpdateSeguimientoCommandHandler : IRequestHandler<UpdateSeguimientoCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSeguimientoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateSeguimientoCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Seguimientos.GetByIdAsync(request.Id);
        if (entity is null) return false;

        entity.ticket_id  = request.TicketId;
        entity.usuario_id = request.UsuarioId;
        entity.comentario = request.Comentario;

        _unitOfWork.Seguimientos.Update(entity);
        await _unitOfWork.SaveAsync();
        return true;
    }
}


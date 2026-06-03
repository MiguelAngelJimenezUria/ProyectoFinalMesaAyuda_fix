using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Seguimiento;

public record DeleteSeguimientoCommand(int Id) : IRequest<bool>;

public class DeleteSeguimientoCommandHandler : IRequestHandler<DeleteSeguimientoCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSeguimientoCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteSeguimientoCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Seguimientos.GetByIdAsync(request.Id);
        if (entity is null) return false;

        _unitOfWork.Seguimientos.Remove(entity);
        await _unitOfWork.SaveAsync();
        return true;
    }
}


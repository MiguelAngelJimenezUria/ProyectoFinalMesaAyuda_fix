using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Usuario;

public record DeleteUsuarioCommand(int Id) : IRequest<bool>;

public class DeleteUsuarioCommandHandler : IRequestHandler<DeleteUsuarioCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUsuarioCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteUsuarioCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Usuarios.GetByIdAsync(request.Id);
        if (entity is null) return false;

        _unitOfWork.Usuarios.Remove(entity);
        await _unitOfWork.SaveAsync();
        return true;
    }
}


using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Usuario;

public record UpdateUsuarioCommand(
    int Id,
    string Nombre,
    string Apellido,
    string Correo,
    string PasswordHash,
    string Rol,
    bool Activo
) : IRequest<bool>;

public class UpdateUsuarioCommandHandler : IRequestHandler<UpdateUsuarioCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUsuarioCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(UpdateUsuarioCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Usuarios.GetByIdAsync(request.Id);
        if (entity is null) return false;

        entity.nombre        = request.Nombre;
        entity.apellido      = request.Apellido;
        entity.correo        = request.Correo;
        entity.password_hash = request.PasswordHash;
        entity.rol           = request.Rol;
        entity.activo        = request.Activo;

        _unitOfWork.Usuarios.Update(entity);
        await _unitOfWork.SaveAsync();
        return true;
    }
}


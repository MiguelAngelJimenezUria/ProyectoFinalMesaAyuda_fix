using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Usuario;

public record CreateUsuarioCommand(
    string Nombre,
    string Apellido,
    string Correo,
    string PasswordHash,
    string Rol,
    bool Activo
) : IRequest<usuario>;

public class CreateUsuarioCommandHandler : IRequestHandler<CreateUsuarioCommand, usuario>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateUsuarioCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<usuario> Handle(CreateUsuarioCommand request, CancellationToken cancellationToken)
    {
        var entity = new usuario
        {
            nombre         = request.Nombre,
            apellido       = request.Apellido,
            correo         = request.Correo,
            password_hash  = BCrypt.Net.BCrypt.HashPassword(request.PasswordHash),
            rol            = request.Rol,
            activo         = request.Activo,
            fecha_creacion = DateTime.UtcNow
        };

        await _unitOfWork.Usuarios.AddAsync(entity);
        await _unitOfWork.SaveAsync();
        return entity;
    }
}


using MediatR;
using ProyectoFinalMesaAyuda.Application.Services;
using ProyectoFinalMesaAyuda.Domain.Ports;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Auth;

// DTO de respuesta al hacer login
public record LoginResponse(
    string Token,
    string Nombre,
    string Apellido,
    string Correo,
    string Rol
);

// Comando de login
public record LoginCommand(
    string Correo,
    string Password
) : IRequest<LoginResponse?>;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(IUnitOfWork unitOfWork, IJwtService jwtService)
    {
        _unitOfWork = unitOfWork;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // Buscar usuario por correo
        var usuarios = await _unitOfWork.Usuarios
            .FindAsync(u => u.correo == request.Correo && u.activo);

        var usuario = usuarios.FirstOrDefault();

        if (usuario is null)
            return null;

        // Verificar password con BCrypt
        bool passwordValido = BCrypt.Net.BCrypt.Verify(request.Password, usuario.password_hash);

        if (!passwordValido)
            return null;

        // Generar token JWT
        var token = _jwtService.GenerarToken(usuario);

        return new LoginResponse(
            Token:    token,
            Nombre:   usuario.nombre,
            Apellido: usuario.apellido,
            Correo:   usuario.correo,
            Rol:      usuario.rol
        );
    }
}


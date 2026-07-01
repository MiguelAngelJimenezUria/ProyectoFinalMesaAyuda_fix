using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.Services;

public interface IJwtService
{
    string GenerarToken(usuario usuario);
}


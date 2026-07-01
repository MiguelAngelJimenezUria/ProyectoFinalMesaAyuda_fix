using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Seguimiento;


public record GetMisSeguimientosQuery(int UsuarioId, string Rol) : IRequest<IEnumerable<seguimiento>>;

public class GetMisSeguimientosQueryHandler : IRequestHandler<GetMisSeguimientosQuery, IEnumerable<seguimiento>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetMisSeguimientosQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<seguimiento>> Handle(GetMisSeguimientosQuery request, CancellationToken cancellationToken)
    {
        if (string.Equals(request.Rol, "Tecnico", StringComparison.OrdinalIgnoreCase))
            return await _unitOfWork.Seguimientos.FindAsync(s => s.ticket.tecnico_id == request.UsuarioId);

        if (string.Equals(request.Rol, "Administrador", StringComparison.OrdinalIgnoreCase))
            return await _unitOfWork.Seguimientos.GetAllAsync();

        // Cliente (o cualquier otro rol no reconocido): solo seguimientos de sus propios tickets
        return await _unitOfWork.Seguimientos.FindAsync(s => s.ticket.cliente_id == request.UsuarioId);
    }
}


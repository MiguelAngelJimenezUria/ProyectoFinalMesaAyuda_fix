using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Ticket;

public record GetMisTicketsQuery(int UsuarioId, string Rol) : IRequest<IEnumerable<ticket>>;

public class GetMisTicketsQueryHandler : IRequestHandler<GetMisTicketsQuery, IEnumerable<ticket>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetMisTicketsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ticket>> Handle(GetMisTicketsQuery request, CancellationToken cancellationToken)
    {
        if (string.Equals(request.Rol, "Tecnico", StringComparison.OrdinalIgnoreCase))
            return await _unitOfWork.Tickets.FindAsync(t => t.tecnico_id == request.UsuarioId);

        if (string.Equals(request.Rol, "Administrador", StringComparison.OrdinalIgnoreCase))
            return await _unitOfWork.Tickets.GetAllAsync();

        // Cliente (o cualquier otro rol no reconocido): solo sus propios tickets creados
        return await _unitOfWork.Tickets.FindAsync(t => t.cliente_id == request.UsuarioId);
    }
}


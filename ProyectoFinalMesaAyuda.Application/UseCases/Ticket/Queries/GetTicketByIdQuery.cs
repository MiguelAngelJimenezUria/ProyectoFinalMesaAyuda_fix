using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Ticket;

public record GetTicketByIdQuery(int Id) : IRequest<ticket?>;

public class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, ticket?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTicketByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ticket?> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Tickets.GetByIdAsync(request.Id);
    }
}


using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Ticket;

public record GetAllTicketsQuery : IRequest<IEnumerable<ticket>>;

public class GetAllTicketsQueryHandler : IRequestHandler<GetAllTicketsQuery, IEnumerable<ticket>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllTicketsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ticket>> Handle(GetAllTicketsQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Tickets.GetAllAsync();
    }
}


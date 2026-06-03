using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Ticket;

public record DeleteTicketCommand(int Id) : IRequest<bool>;

public class DeleteTicketCommandHandler : IRequestHandler<DeleteTicketCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTicketCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteTicketCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Tickets.GetByIdAsync(request.Id);
        if (entity is null) return false;

        _unitOfWork.Tickets.Remove(entity);
        await _unitOfWork.SaveAsync();
        return true;
    }
}


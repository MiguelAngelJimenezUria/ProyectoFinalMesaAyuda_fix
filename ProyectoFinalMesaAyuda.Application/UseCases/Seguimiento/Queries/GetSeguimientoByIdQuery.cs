using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Seguimiento;

public record GetSeguimientoByIdQuery(int Id) : IRequest<seguimiento?>;

public class GetSeguimientoByIdQueryHandler : IRequestHandler<GetSeguimientoByIdQuery, seguimiento?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSeguimientoByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<seguimiento?> Handle(GetSeguimientoByIdQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Seguimientos.GetByIdAsync(request.Id);
    }
}


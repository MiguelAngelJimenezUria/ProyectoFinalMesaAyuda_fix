using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Seguimiento;

public record GetAllSeguimientosQuery : IRequest<IEnumerable<seguimiento>>;

public class GetAllSeguimientosQueryHandler : IRequestHandler<GetAllSeguimientosQuery, IEnumerable<seguimiento>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllSeguimientosQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<seguimiento>> Handle(GetAllSeguimientosQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Seguimientos.GetAllAsync();
    }
}


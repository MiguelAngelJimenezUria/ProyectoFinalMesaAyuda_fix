using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Usuario;

public record GetAllUsuariosQuery : IRequest<IEnumerable<usuario>>;

public class GetAllUsuariosQueryHandler : IRequestHandler<GetAllUsuariosQuery, IEnumerable<usuario>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllUsuariosQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<usuario>> Handle(GetAllUsuariosQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Usuarios.GetAllAsync();
    }
}


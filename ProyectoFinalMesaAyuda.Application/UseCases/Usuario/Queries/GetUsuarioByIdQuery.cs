using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Usuario;

public record GetUsuarioByIdQuery(int Id) : IRequest<usuario?>;

public class GetUsuarioByIdQueryHandler : IRequestHandler<GetUsuarioByIdQuery, usuario?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetUsuarioByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<usuario?> Handle(GetUsuarioByIdQuery request, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Usuarios.GetByIdAsync(request.Id);
    }
}


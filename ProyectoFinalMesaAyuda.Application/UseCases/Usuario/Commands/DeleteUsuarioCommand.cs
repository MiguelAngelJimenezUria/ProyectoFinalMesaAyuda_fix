using MediatR;
using ProyectoFinalMesaAyuda.Domain.Ports;
using System.Linq;

namespace ProyectoFinalMesaAyuda.Application.UseCases.Usuario;

public record DeleteUsuarioCommand(int Id) : IRequest<bool>;

public class DeleteUsuarioCommandHandler : IRequestHandler<DeleteUsuarioCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUsuarioCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(DeleteUsuarioCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Usuarios.GetByIdAsync(request.Id);
        if (entity is null) return false;

        // Verificar si el usuario tiene referencias en tickets (como cliente o técnico)
        // o en seguimientos. Si las tiene, un borrado físico violaría las FKs
        // (cliente_id, tecnico_id, usuario_id no son nulables), así que se hace
        // un borrado lógico (soft delete) desactivando al usuario en su lugar.
        var ticketsRelacionados = await _unitOfWork.Tickets
            .FindAsync(t => t.cliente_id == request.Id || t.tecnico_id == request.Id);

        var seguimientosRelacionados = await _unitOfWork.Seguimientos
            .FindAsync(s => s.usuario_id == request.Id);

        bool tieneReferencias = ticketsRelacionados.Any() || seguimientosRelacionados.Any();

        if (tieneReferencias)
        {
            // Soft delete: se conserva el registro para no romper la integridad
            // referencial, pero queda inactivo (no puede loguearse ni operar).
            entity.activo = false;
            _unitOfWork.Usuarios.Update(entity);
        }
        else
        {
            // Sin referencias: se puede eliminar físicamente sin riesgo.
            _unitOfWork.Usuarios.Remove(entity);
        }

        await _unitOfWork.SaveAsync();
        return true;
    }
}


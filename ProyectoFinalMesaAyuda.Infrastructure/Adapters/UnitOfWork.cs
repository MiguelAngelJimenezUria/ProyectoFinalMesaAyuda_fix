using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure.Data;

namespace ProyectoFinalMesaAyuda.Infrastructure.Adapters;

public class UnitOfWork : IUnitOfWork
{
    private readonly ProyectoFinalEmpresarialesDbContext _context;

    private IGenericRepository<ticket>?      _tickets;
    private IGenericRepository<usuario>?     _usuarios;
    private IGenericRepository<seguimiento>? _seguimientos;

    public UnitOfWork(ProyectoFinalEmpresarialesDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<ticket>      Tickets      => _tickets      ??= new GenericRepository<ticket>(_context);
    public IGenericRepository<usuario>     Usuarios     => _usuarios     ??= new GenericRepository<usuario>(_context);
    public IGenericRepository<seguimiento> Seguimientos => _seguimientos ??= new GenericRepository<seguimiento>(_context);

    public async Task<int> SaveAsync()
        => await _context.SaveChangesAsync();

    public void Dispose()
        => _context.Dispose();
}
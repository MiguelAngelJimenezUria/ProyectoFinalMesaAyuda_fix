using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Domain.Ports;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<ticket>      Tickets      { get; }
    IGenericRepository<usuario>     Usuarios     { get; }
    IGenericRepository<seguimiento> Seguimientos { get; }
    
    Task<int> SaveAsync();
}
using Microsoft.EntityFrameworkCore;
using ProyectoFinalMesaAyuda.Application.UseCases.Usuario;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure.Adapters;
using ProyectoFinalMesaAyuda.Infrastructure.Data;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetAllUsuariosQuery).Assembly));

builder.Services.AddDbContext<ProyectoFinalEmpresarialesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

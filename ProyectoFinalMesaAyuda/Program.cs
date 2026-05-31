using Microsoft.EntityFrameworkCore;
using ProyectoFinalMesaAyuda.Domain.Ports;
using ProyectoFinalMesaAyuda.Infrastructure.Adapters;
using ProyectoFinalMesaAyuda.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

// DbContext
builder.Services.AddDbContext<ProyectoFinalEmpresarialesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Patrón Repositorio + UnitOfWork (Arquitectura Hexagonal)
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

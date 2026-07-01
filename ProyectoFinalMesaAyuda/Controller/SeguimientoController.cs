using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ProyectoFinalMesaAyuda.Application.UseCases.Seguimiento;

namespace ProyectoFinalMesaAyuda.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SeguimientoController : ControllerBase
{
    private readonly IMediator _mediator;

    public SeguimientoController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpGet]
    [Authorize(Roles = "Administrador,Tecnico")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllSeguimientosQuery());
        return Ok(result);
    }

    // Seguimientos de tickets en los que participa el usuario autenticado:
    // Cliente -> tickets que creó | Tecnico -> tickets asignados | Admin -> todos
    [HttpGet("mis-seguimientos")]
    [Authorize(Roles = "Administrador,Tecnico,Cliente")]
    public async Task<IActionResult> GetMisSeguimientos()
    {
        var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioIdClaim is null || !int.TryParse(usuarioIdClaim, out var usuarioId))
            return Unauthorized();

        var rol = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var result = await _mediator.Send(new GetMisSeguimientosQuery(usuarioId, rol));
        return Ok(result);
    }
    
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Administrador,Tecnico,Cliente")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetSeguimientoByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }
    
    [HttpPost]
    [Authorize(Roles = "Administrador,Tecnico,Cliente")] 
    public async Task<IActionResult> Create([FromBody] CreateSeguimientoCommand command)
    {
        var created = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = created.seguimiento_id }, created);
    }
    
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador,Tecnico")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSeguimientoCommand command)
    {
        if (id != command.Id) return BadRequest("El id de la ruta no coincide con el del cuerpo.");
        var updated = await _mediator.Send(command);
        return updated ? NoContent() : NotFound();
    }


    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]          // Solo Admin elimina seguimientos
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _mediator.Send(new DeleteSeguimientoCommand(id));
        return deleted ? NoContent() : NotFound();
    }
}

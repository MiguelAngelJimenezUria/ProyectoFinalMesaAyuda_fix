using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalMesaAyuda.Application.UseCases.Usuario;

namespace ProyectoFinalMesaAyuda.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]                          // todos los endpoints requieren estar autenticado
public class UsuarioController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsuarioController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    [HttpGet]
    [Authorize(Roles = "Administrador")]     // solo Admin ve todos los usuarios
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllUsuariosQuery());
        return Ok(result);
    }
    
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetUsuarioByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }
    
    [HttpPost]
    [AllowAnonymous]                  
    public async Task<IActionResult> Create([FromBody] CreateUsuarioCommand command)
    {
        var esAdminAutenticado = User.Identity is { IsAuthenticated: true } && User.IsInRole("Administrador");

        var safeCommand = esAdminAutenticado
            ? command
            : command with { Rol = "Cliente", Activo = true };

        var created = await _mediator.Send(safeCommand);
        return CreatedAtAction(nameof(GetById), new { id = created.usuario_id }, created);
    }
    
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUsuarioCommand command)
    {
        if (id != command.Id) return BadRequest("El id de la ruta no coincide con el del cuerpo.");
        var updated = await _mediator.Send(command);
        return updated ? NoContent() : NotFound();
    }
    
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]     // solo Admin elimina usuarios
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _mediator.Send(new DeleteUsuarioCommand(id));
        return deleted ? NoContent() : NotFound();
    }
}

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ProyectoFinalMesaAyuda.Application.Services;
using ProyectoFinalMesaAyuda.Application.UseCases.Ticket;

namespace ProyectoFinalMesaAyuda.Controller;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ITicketReportService _reportService;

    public TicketController(IMediator mediator, ITicketReportService reportService)
    {
        _mediator      = mediator;
        _reportService = reportService;
    }
    
    [HttpGet]
    [Authorize(Roles = "Administrador,Tecnico")]   // Admin y Técnico ven todos los tickets
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllTicketsQuery());
        return Ok(result);
    }
    
    // Cliente -> los que él creó | Tecnico -> los que tiene asignados | Admin -> todos
    [HttpGet("mis-tickets")]
    [Authorize(Roles = "Administrador,Tecnico,Cliente")]
    public async Task<IActionResult> GetMisTickets()
    {
        var usuarioIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (usuarioIdClaim is null || !int.TryParse(usuarioIdClaim, out var usuarioId))
            return Unauthorized();

        var rol = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        var result = await _mediator.Send(new GetMisTicketsQuery(usuarioId, rol));
        return Ok(result);
    }
    
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Administrador,Tecnico,Cliente")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetTicketByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }
    
    [HttpPost]
    [Authorize(Roles = "Administrador,Tecnico,Cliente")]   // Cualquier rol puede abrir un ticket
    public async Task<IActionResult> Create([FromBody] CreateTicketCommand command)
    {
        var created = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = created.ticket_id }, created);
    }
    
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Administrador,Tecnico")]   // Solo Admin y Técnico actualizan tickets
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTicketCommand command)
    {
        if (id != command.Id) return BadRequest("El id de la ruta no coincide con el del cuerpo.");
        var updated = await _mediator.Send(command);
        return updated ? NoContent() : NotFound();
    }
    
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Administrador")]           // Solo Admin elimina tickets
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _mediator.Send(new DeleteTicketCommand(id));
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("{id:int}/reporte")]
    [Authorize(Roles = "Administrador,Tecnico")]   // Solo Admin y Técnico generan reportes
    public async Task<IActionResult> GetReport(int id)
    {
        var pdf = await _reportService.GenerarReportePdfAsync(id);
        if (pdf is null) return NotFound();
        return File(pdf, "application/pdf", $"ticket_{id}_reporte.pdf");
    }
}

using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalMesaAyuda.Application.UseCases.Auth;

namespace ProyectoFinalMesaAyuda.Controller;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    // Inicia sesión y retorna un token JWT.
    
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
    {
        var result = await _mediator.Send(command);

        if (result is null)
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        return Ok(result);
    }
}


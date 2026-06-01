using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [Authorize]
    [HttpGet("protegido")]
    public IActionResult Protegido()
    {
        return Ok(new
        {
            mensaje = "Acceso permitido. El token JWT es válido."
        });
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("solo-admin")]
    public IActionResult SoloAdmin()
    {
        return Ok(new
        {
            mensaje = "Acceso permitido solo para Administrador."
        });
    }
}
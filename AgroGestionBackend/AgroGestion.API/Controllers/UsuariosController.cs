using AgroGestion.Application.DTOs.Usuarios;
using AgroGestion.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroGestion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var usuarios = await _usuarioService.GetAllAsync();
        return Ok(usuarios);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var usuario = await _usuarioService.GetByIdAsync(id);

        if (usuario == null)
            return NotFound(new { mensaje = "Usuario no encontrado." });

        return Ok(usuario);
    }

    [HttpGet("buscar")]
    public async Task<IActionResult> Search([FromQuery] string texto)
    {
        var usuarios = await _usuarioService.SearchAsync(texto);
        return Ok(usuarios);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateUsuarioRequest request)
    {
        try
        {
            var usuario = await _usuarioService.UpdateAsync(id, request);

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            return Ok(usuario);
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var eliminado = await _usuarioService.DeleteAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Usuario no encontrado." });

            return Ok(new { mensaje = "Usuario eliminado correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}
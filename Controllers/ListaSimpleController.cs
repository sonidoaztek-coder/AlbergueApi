using Microsoft.AspNetCore.Mvc;
using AlbergueApi.Data.AlbergueApi.Data;
using AlbergueApi.Data.Models;

namespace AlbergueApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListaSimpleController(MigrantesContext context) : ControllerBase
{
    private readonly MigrantesContext _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<sp_UsuariosListaSimpleResult>>> GetListaSimple()
    {
        try 
        {
            var result = await _context.Procedures.sp_UsuariosListaSimpleAsync();
            if (result == null)
                return NotFound("No se retornaron datos o la conexión falló");

            var Activo = result.Where(x => x.Estatus != null &&
                x.Estatus.ToLower().Trim() == "activo").ToList();

            return Ok(Activo);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error: {ex.Message}");
        }
    }
}

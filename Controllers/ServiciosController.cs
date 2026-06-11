using Microsoft.AspNetCore.Mvc;
using SerialesAPI.DTO;
using SerialesAPI.Interface;

namespace SerialesAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiciosController(
    ISerialService service,
    ILogger<ServiciosController> logger) : ControllerBase
{
    private readonly ISerialService _service = service;
    private readonly ILogger<ServiciosController> _logger = logger;

    [HttpPost("Seriales")]
    public async Task<IActionResult> RecibirSeriales(
        [FromBody] List<SerialDetalleDto> seriales)
    {
        try
        {

            if (seriales == null || seriales.Count == 0)
                return BadRequest("No se recibieron seriales.");
            await _service.GuardarAsync(seriales);

            _logger.LogInformation("Se recibieron {Cantidad} seriales.",seriales.Count);
            return Ok(new
            {
                Success = true,
                Cantidad = seriales.Count
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,"Error guardando seriales.");
            Console.WriteLine($"Error {ex.Message}");
            return StatusCode(500, ex.Message);
        }
    }
}
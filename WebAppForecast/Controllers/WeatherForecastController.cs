using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebAppForeCast.Services;

namespace WebAppForeCast.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ILogger<WeatherForecastController> _logger;
        private readonly WeatherService _service;
        private readonly Logservice _logService;

        public WeatherForecastController(ILogger<WeatherForecastController> logger,
                WeatherService service,
                Logservice logservice)
        {
            _logger = logger;
            _service = service;
            _logService = logservice;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public async Task<ActionResult<IEnumerable<WeatherForecast>>> Get()
        {
            try
            {
                await _logService.LogAsync("INFORMATION", "Obteniendo todas las previsiones del tiempo");
                var result = _service.GetAll();
                await _logService.LogAsync("INFORMATION", $"Se obtuvieron {result.Count()} previsiones del tiempo exitosamente");
                return Ok(result);
            }
            catch (Exception ex)
            {
                await _logService.LogAsync("ERROR", "Error al obtener las previsiones del tiempo", ex);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpGet("{id}", Name = "GetWeatherForecastById")]
        public async Task<ActionResult<WeatherForecast>> Get(string id)
        {
            try
            {
                var forecast = _service.GetById(id);
                if (forecast == null)
                {
                    await _logService.LogAsync("WARNING", $"Previsión del tiempo con ID {id} no encontrada");
                    return NotFound();
                }
                await _logService.LogAsync("INFORMATION", $"Previsión del tiempo con ID {id} obtenida exitosamente");
                return Ok(forecast);
            }
            catch (Exception ex)
            {
                await _logService.LogAsync("ERROR", $"Error al obtener la previsión del tiempo con ID {id}", ex);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPost]
        public async Task<ActionResult<WeatherForecast>> Create(WeatherForecast forecast)
        {
            try
            {
                await _logService.LogAsync("INFORMATION", "Intentando crear nueva previsión del tiempo");
                var createdForecast = _service.Create(forecast);
                await _logService.LogAsync("INFORMATION", $"Previsión del tiempo creada exitosamente con ID {createdForecast.Id}");
                return CreatedAtAction(nameof(Get), new { id = createdForecast.Id }, createdForecast);
            }
            catch (Exception ex)
            {
                await _logService.LogAsync("ERROR", "Error al crear la previsión del tiempo", ex);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, WeatherForecast updatedForecast)
        {
            try
            {
                await _logService.LogAsync("INFORMATION", $"Intentando actualizar previsión del tiempo con ID {id}");
                if (!_service.Update(id, updatedForecast))
                {
                    await _logService.LogAsync("WARNING", $"Previsión del tiempo con ID {id} no encontrada para actualizar");
                    return NotFound();
                }
                await _logService.LogAsync("INFORMATION", $"Previsión del tiempo con ID {id} actualizada exitosamente");
                return NoContent();
            }
            catch (Exception ex)
            {
                await _logService.LogAsync("ERROR", $"Error al actualizar la previsión del tiempo con ID {id}", ex);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _logService.LogAsync("INFORMATION", $"Intentando eliminar previsión del tiempo con ID {id}");
                if (!_service.Delete(id))
                {
                    await _logService.LogAsync("WARNING", $"Previsión del tiempo con ID {id} no encontrada para eliminar");
                    return NotFound();
                }
                await _logService.LogAsync("INFORMATION", $"Previsión del tiempo con ID {id} eliminada exitosamente");
                return NoContent();
            }
            catch (Exception ex)
            {
                await _logService.LogAsync("ERROR", $"Error al eliminar la previsión del tiempo con ID {id}", ex);
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }
}

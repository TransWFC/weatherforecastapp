using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppForeCast.Data;
using WebAppForeCast.Models;

namespace WebAppForeCast.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Roles = "Admin")]
    public class LogController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LogController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("recent")]
        public async Task<ActionResult<IEnumerable<LogEntry>>> GetRecentLogs()
        {
            var logs = await _context.LogEntries
                .OrderByDescending(l => l.Timestamp)
                .Take(100)
                .ToListAsync();

            return Ok(logs);
        }

        [HttpGet("count/{level}")]
        public async Task<ActionResult<int>> GetLogCountByLevel(string level)
        {
            if (string.IsNullOrEmpty(level))
            {
                return BadRequest("El nivel de log es requerido");
            }

            var count = await _context.LogEntries
                .Where(l => l.Level.ToUpper() == level.ToUpper())
                .CountAsync();

            return Ok(count);
        }
    }
}
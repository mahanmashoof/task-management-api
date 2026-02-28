using Microsoft.AspNetCore.Mvc;

namespace TaskManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetHealth()
        {
            var response = new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Service = "Task Management API",
                Version = "1.0.0"
            };

            return Ok(response); // 200 OK
        }

        [HttpGet("ping")]
        public IActionResult Ping()
        {
            return Ok(new { Message = "Pong! API is alive." }); // 200 OK
        }

        [HttpGet("{name}")]
        public IActionResult SayHello(string name)
        {
            // Validation example
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { Error = "Name cannot be empty." }); // 400 Bad Request
            }

            if (name.Length > 50)
            {
                return BadRequest(new { Error = "Name is too long (max 50 characters)." }); // 400 Bad Request
            }

            return Ok(new { Message = $"Hello, {name}! Welcome to Task Management API." }); // 200 OK
        }
    }
}
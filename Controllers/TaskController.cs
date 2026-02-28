using Microsoft.AspNetCore.Mvc;

namespace TaskManagementApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAllTasks()
        {
            var tasks = new[]
            {
                new { Id = 1, Title = "Learn .NET", IsCompleted = false },
                new { Id = 2, Title = "Build API", IsCompleted = false },
                new { Id = 3, Title = "Deploy to Azure", IsCompleted = false }
            };

            return Ok(tasks);
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace TaskAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskController : Controller
    {
        public async Task<IActionResult> Index()
        {
            return View();
        }
    }
}

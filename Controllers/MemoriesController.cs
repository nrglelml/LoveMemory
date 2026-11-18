using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoveMemory.Controllers;

[Authorize]
[Route("anilar")]
public class MemoriesController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View();
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LoveMemory.Controllers;

[Authorize]
[Route("anilar")]
public class AnilarController : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View();
}

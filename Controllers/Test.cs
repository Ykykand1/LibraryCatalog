
using Microsoft.AspNetCore.Mvc;

namespace LibraryCatalog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class Test : ControllerBase
{
    [HttpGet]
    public ActionResult<string> Get()
    {
        return Ok("Hello World!");
    }

    [HttpPost]
    public ActionResult<string> Post([FromBody] string mssg)
    {
        return Ok($"Hello {mssg}");
    }
}
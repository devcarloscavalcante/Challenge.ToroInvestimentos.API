using Asp.Versioning;
using Challenge.ToroInvestimentos.API.Models.Request;
using Microsoft.AspNetCore.Mvc;

namespace Challenge.ToroInvestimentos.API.Controllers.v1;

[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/orders")]
public class OrderController : ControllerBase
{
    [HttpPost]
    public IActionResult Send([FromBody] OrderRequest order)
    {
        return View();
    }
}

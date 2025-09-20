using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Challenge.ToroInvestimentos.API.Controllers.v1;

[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/products")]
public class ProductController : ControllerBase
{
    [HttpGet("{customerId}")]
    public async Task<IActionResult> GetProducts([FromRoute] string customerId, CancellationToken cancellationToken)
    {
        return View();
    }
}

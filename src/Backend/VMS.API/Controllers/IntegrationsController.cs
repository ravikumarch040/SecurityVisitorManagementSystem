using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class IntegrationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAvailableIntegrations()
    {
        var integrations = new[]
        {
            new { name = "Calendar", status = "not_configured" },
            new { name = "Messaging", status = "not_configured" },
            new { name = "AccessControl", status = "not_configured" },
            new { name = "WiFiProvisioning", status = "not_configured" }
        };

        return Ok(integrations);
    }
}

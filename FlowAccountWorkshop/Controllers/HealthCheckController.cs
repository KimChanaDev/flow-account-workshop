using FlowAccountWorkshop.BusinessFlow.HealthCheck;
using FlowAccountWorkshop.Models.Entities;
using FlowAccountWorkshop.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FlowAccountWorkshop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthCheckController : ControllerBase
{

    [HttpGet(Name = "HealthCheck")]
    public IActionResult Get(IBaseRepository baseRepository)
    {
        HealthCheckEntity? health = new HealthCheckBusinessFlow(baseRepository).CheckHealth();

        if (health == null)
        {
            return NotFound();
        }
        return Ok(health);
    }
}

using Microsoft.AspNetCore.Mvc;

namespace LearningCRM.Api.Controllers;

    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public ActionResult Get()
        {
            return Ok(new
                {message = "CRM API is running." });
        }
    }


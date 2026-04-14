using Microsoft.AspNetCore.Mvc;

namespace One_Stop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("API Working");
        }
    }
}
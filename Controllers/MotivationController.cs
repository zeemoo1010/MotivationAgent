using Microsoft.AspNetCore.Mvc;
using MotivationAgent.Entity;
using MotivationAgent.Service;

namespace MotivationAgent.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MotivationController : ControllerBase
    {
        private readonly MotivationService _motivationService;

        public MotivationController(MotivationService motivationService)
        {
            _motivationService = motivationService;
        }

        [HttpPost]
        public IActionResult GetMotivation([FromBody] TelexMessage telexMessage)
        {
            var response = _motivationService.GenerateResponse(telexMessage.Message ?? "");
            return Ok(new { reply = response });
        }
    }

}

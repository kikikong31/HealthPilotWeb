using HealthPilot.Domain.Shared.Common.Result;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HealthPilot.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public ApiResult<string> Get()
        {
            return ApiResult<string>.Ok("HealthPilot Web API is running.");
        }

        [HttpGet("string")]
        public string Getstring()
        {
            return "string";
        }



        [HttpGet("bool")]
        public bool Getbool()
        {
            return true;
        }

        [HttpGet("Error")]
        public string GetError(string? text)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                return text;
            }
            else
            {
                throw new ArgumentException("This is a test exception from TestController.");
            }

        }
    }
}

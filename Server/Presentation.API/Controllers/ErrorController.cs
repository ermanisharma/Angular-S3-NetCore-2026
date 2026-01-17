using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Presentation.API.Models;

namespace Presentation.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ErrorController : ControllerBase
    {
        private readonly ILogger<ErrorController> _logger;
        private readonly IWebHostEnvironment _environment;

        public ErrorController(ILogger<ErrorController> logger, IWebHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        [HttpGet]
        [HttpPost]
        [HttpPut]
        [HttpDelete]
        public IActionResult Error()
        {
            var exceptionHandlerPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            var exception = exceptionHandlerPathFeature?.Error;

            if (exception != null)
            {
                _logger.LogError(exception, "Unhandled exception occurred at {Path}", exceptionHandlerPathFeature?.Path);

                var response = new ErrorResponse
                {
                    Error = "An error occurred while processing your request",
                    Details = _environment.IsDevelopment() ? exception.Message : null,
                    StatusCode = 500
                };

                return StatusCode(500, response);
            }

            return StatusCode(500, new ErrorResponse
            {
                Error = "An unknown error occurred",
                StatusCode = 500
            });
        }
    }
}

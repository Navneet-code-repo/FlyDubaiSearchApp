using FlyDubaiSearchApp.Application.Common.Enum;
using FlyDubaiSearchApp.Application.Common.Extensions;
using FlyDubaiSearchApp.Application.Common.Responses;
using FlyDubaiSearchApp.Application.Features.Auth.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlyDubaiSearchApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new ApiResponse(400, (new ApiError(ResponseMessageEnum.ValidationError.GetDescription(), ModelStateExtension.AllErrors(ModelState)))));

            var response = await _mediator.Send(request);
            return Ok(new ApiResponse(ResponseMessageEnum.Success.GetDescription(), response, 200));
        }
    }
}

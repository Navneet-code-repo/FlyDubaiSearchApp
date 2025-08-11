namespace FlyDubaiSearchApp.API.Controllers
{
    using FlyDubaiSearchApp.Application.Common.Enum;
    using FlyDubaiSearchApp.Application.Common.Extensions;
    using FlyDubaiSearchApp.Application.Common.Responses;
    using FlyDubaiSearchApp.Application.Features.BookingDetails.Queries;
    using FlyDubaiSearchApp.Application.Features.BookingDetails.Commands;
    using MediatR;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Serilog;

    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Requires JWT token
    public class ReservationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReservationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("AddReservation")]
        public async Task<IActionResult> CreateReservation([FromBody] ReservationCommand command)
        {
            Log.Information("Creating reservation for user: {User}", User.Identity?.Name);
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse(400, (new ApiError(ResponseMessageEnum.ValidationError.GetDescription(), ModelStateExtension.AllErrors(ModelState)))));
            }
            var response = await _mediator.Send(command);
            return Ok(new ApiResponse(ResponseMessageEnum.Success.GetDescription(), response, 200));
        }

        [HttpGet("FilterReservation")]
        [Authorize]
        public async Task<IActionResult> FilterReservations([FromQuery] FilterReservationsDynamicQuery query)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse(400, (new ApiError(ResponseMessageEnum.ValidationError.GetDescription(), ModelStateExtension.AllErrors(ModelState)))));
            }
            var result = await _mediator.Send(query);
            if (result.Count > 0)
            {
                return Ok(new ApiResponse(ResponseMessageEnum.Success.GetDescription(), result, 200));
            }
            else
            {
                Log.Information(ResponseMessageEnum.NotFound.GetDescription());
                return NotFound(new { message = ResponseMessageEnum.NotFound.GetDescription() });
            }
          
        }

        [HttpGet("GetReservationHistory")]
        [Authorize]
        public async Task<IActionResult> GetReservationHistory()
        {
            var query = new GetReservationHistoryQuery();
            var result = await _mediator.Send(query);
            if (result.Count > 0)
            {
                return Ok(new ApiResponse(ResponseMessageEnum.Success.GetDescription(), result, 200));
            }
            else
            {
                Log.Information(ResponseMessageEnum.NotFound.GetDescription());
                return NotFound(new { message = ResponseMessageEnum.NotFound.GetDescription() });
            }
        }
    }

}

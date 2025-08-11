using FlyDubaiSearchApp.Application.Common.Enum;
using FlyDubaiSearchApp.Application.Common.Extensions;
using FlyDubaiSearchApp.Application.Exceptions;
using FlyDubaiSearchApp.Application.Features.BookingDetails.Responses;
using FlyDubaiSearchApp.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace FlyDubaiSearchApp.Application.Features.BookingDetails.Queries
{
    public class GetReservationHistoryHandler : IRequestHandler<GetReservationHistoryQuery, List<ReservationHistoryDto>>
    {
        private readonly IReservationRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetReservationHistoryHandler(IReservationRepository repository, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<ReservationHistoryDto>> Handle(GetReservationHistoryQuery request, CancellationToken cancellationToken)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                throw new ApiException(401,ResponseMessageEnum.Forbidden.GetDescription());

            var reservations = await _repository.GetByUserIdAsync(userId, cancellationToken);

            return reservations.Select(r => new ReservationHistoryDto
            {
                Id = r.Id,
                GuestName = r.GuestName,
                Email = r.Email,
                HotelName=r.HotelName,
                PhoneNumber = r.PhoneNumber,
                Age = r.Age,
                CheckinDate = r.CheckinDate,
                CheckoutDate = r.CheckoutDate,
                BookingDate = r.BookingDate
            }).ToList();
        }
    }
}

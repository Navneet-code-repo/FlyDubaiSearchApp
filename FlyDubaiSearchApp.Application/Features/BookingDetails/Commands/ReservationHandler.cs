using FlyDubaiSearchApp.Application.Common.Enum;
using FlyDubaiSearchApp.Application.Common.Extensions;
using FlyDubaiSearchApp.Application.Exceptions;
using FlyDubaiSearchApp.Application.Features.BookingDetails.Responses;
using FlyDubaiSearchApp.Application.Interfaces;
using FlyDubaiSearchApp.DomainModel.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace FlyDubaiSearchApp.Application.Features.BookingDetails.Commands
{
    public class ReservationHandler : IRequestHandler<ReservationCommand, ReservationResponse>
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReservationHandler(IReservationRepository reservationRepository, IHttpContextAccessor httpContextAccessor)
        {
            _reservationRepository = reservationRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<ReservationResponse> Handle(ReservationCommand request, CancellationToken cancellationToken)
        {
            if(request.CheckoutDate< request.CheckinDate)
            {
                throw new ApiException(400, ResponseMessageEnum.DateInputValidation.GetDescription());
            }
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new ApiException(401, ResponseMessageEnum.Forbidden.GetDescription());
            }

            var userId = Guid.Parse(userIdClaim);

            var reservation = new Reservation
            {
                Id = Guid.NewGuid(),
                GuestName = request.GuestName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                HotelName = request.HotelName,
                CheckinDate = request.CheckinDate,
                CheckoutDate = request.CheckoutDate,
                BookingDate = DateTime.Today,
                Age = request.Age,
                UserId = userId
            };

            var savedReservation = await _reservationRepository.CreateReservationAsync(reservation, cancellationToken);

            return new ReservationResponse
            {
                    UserId = savedReservation.UserId,
                    ResponseStatus = true,
                    ResponseMessage = ResponseMessageEnum.Success.GetDescription()
            };
        }
    }
}

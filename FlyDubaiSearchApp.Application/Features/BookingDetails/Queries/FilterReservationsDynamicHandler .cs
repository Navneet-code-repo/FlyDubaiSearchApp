using FlyDubaiSearchApp.Application.Common.Enum;
using FlyDubaiSearchApp.Application.Common.Extensions;
using FlyDubaiSearchApp.Application.Exceptions;
using FlyDubaiSearchApp.Application.Features.BookingDetails.Responses;
using FlyDubaiSearchApp.Application.Interfaces;
using FlyDubaiSearchApp.DomainModel.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace FlyDubaiSearchApp.Application.Features.BookingDetails.Queries
{
    public class FilterReservationsDynamicHandler : IRequestHandler<FilterReservationsDynamicQuery, List<ReservationHistoryDto>>
    {
        private readonly IReservationRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FilterReservationsDynamicHandler(IReservationRepository repository, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<ReservationHistoryDto>> Handle(FilterReservationsDynamicQuery request, CancellationToken cancellationToken)
        {
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                throw new ApiException(401, ResponseMessageEnum.Forbidden.GetDescription());

            var reservations = await _repository.GetByUserIdAsync(userId, cancellationToken);

            // Filtering
            IEnumerable<Reservation> filtered = reservations;

            switch (request.FilterKey)
            {
                case ReservationFilterKey.HotelName:
                    if (!string.IsNullOrWhiteSpace(request.FilterValue))
                    {
                        // Validate filter value: only letters, numbers, and spaces allowed
                        if (!Regex.IsMatch(request.FilterValue, @"^[a-zA-Z0-9\s]+$"))
                        {
                            throw new ApiException(400, ResponseMessageEnum.FilterValueValidation.GetDescription());
                        }

                        // Filter by hotel name (case-insensitive)
                        filtered = filtered
                            .Where(r => r.HotelName != null &&
                                        r.HotelName.Equals(request.FilterValue, StringComparison.OrdinalIgnoreCase));
                    }
                    else
                    {
                        // No filter value — sort by hotel name in requested direction
                        filtered = request.SortOrder == ReservationSortBy.DESC
                            ? filtered.OrderByDescending(r => r.HotelName ?? string.Empty)
                            : filtered.OrderBy(r => r.HotelName ?? string.Empty);
                    }
                    break;


                case ReservationFilterKey.BookingDate:
                    if (string.IsNullOrWhiteSpace(request.FilterValue))
                    {
                        // No filter value — sort by booking date in requested direction
                        filtered = request.SortOrder == ReservationSortBy.DESC
                            ? filtered.OrderBy(r => r.BookingDate)
                            : filtered.OrderByDescending(r => r.BookingDate);
                    }
                    else if (DateTime.TryParse(request.FilterValue, out var bookingDate))
                    {
                        // Filter by exact booking date
                        filtered = filtered.Where(r => r.BookingDate.Date == bookingDate.Date);
                    }
                    else
                    {
                        // Invalid date format — throw exception
                        throw new ApiException(400, ResponseMessageEnum.FilterValueValidation.GetDescription());
                    }
                    break;

            }

            // Pagination
            filtered = filtered
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize);

            return filtered.Select(r => new ReservationHistoryDto
            {
                Id = r.Id,
                GuestName = r.GuestName,
                Email = r.Email,
                HotelName= r.HotelName,
                PhoneNumber = r.PhoneNumber,
                Age = r.Age,
                CheckinDate = r.CheckinDate,
                CheckoutDate = r.CheckoutDate,
                BookingDate = r.BookingDate
            }).ToList();
        }
    }

}

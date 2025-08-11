using FlyDubaiSearchApp.Application.Features.BookingDetails.Responses;
using MediatR;

namespace FlyDubaiSearchApp.Application.Features.BookingDetails.Queries
{

    public class GetReservationHistoryQuery : IRequest<List<ReservationHistoryDto>>
    { // No fields needed—user context will be extracted in the handler }
    }
}

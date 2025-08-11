namespace FlyDubaiSearchApp.Application.Features.BookingDetails.Responses
{
    public class ReservationResponse
    {
        public Guid? UserId { get; set; }
        public bool ResponseStatus { get; set; }
        public string ResponseMessage { get; set; }
    }
}

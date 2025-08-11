namespace FlyDubaiSearchApp.Application.Features.BookingDetails.Responses
{
    public class ReservationHistoryDto
    {
        public Guid Id { get; set; }
        public string GuestName { get; set; }
        public string HotelName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int Age { get; set; }
        public DateTime CheckinDate { get; set; }
        public DateTime CheckoutDate { get; set; }
        public DateTime BookingDate { get; set; }
    }
}

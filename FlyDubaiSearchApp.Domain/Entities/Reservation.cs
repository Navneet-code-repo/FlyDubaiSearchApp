using System.ComponentModel.DataAnnotations;

namespace FlyDubaiSearchApp.DomainModel.Entities
{
    public class Reservation
    {
        public Guid Id { get; set; }

        [Required]
        public string GuestName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string HotelName { get; set; }

        [Required]
        public DateTime CheckinDate { get; set; }

        [Required]
        public DateTime CheckoutDate { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        [Range(0, 120)]
        public int Age { get; set; }

        public Guid UserId { get; set; } // Link to the authenticated user
    }

}

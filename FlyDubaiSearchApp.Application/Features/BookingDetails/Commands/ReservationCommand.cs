using FlyDubaiSearchApp.Application.Features.BookingDetails.Responses;
using FlyDubaiSearchApp.Domain.Validation;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace FlyDubaiSearchApp.Application.Features.BookingDetails.Commands
{
    public class ReservationCommand : IRequest<ReservationResponse>
    {
        [Required(ErrorMessage = "GuestName is required")]
        public string GuestName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Hotel Name is required")]
        public string HotelName { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        [FutureOrTodayDate]
        public DateTime CheckinDate { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        [FutureOrTodayDate]
        public DateTime CheckoutDate { get; set; }

        [Required(ErrorMessage = "Age is required")]
        [Range(0, 120, ErrorMessage = "Age must be between 0 and 120")]
        public int Age { get; set; }
    }
}

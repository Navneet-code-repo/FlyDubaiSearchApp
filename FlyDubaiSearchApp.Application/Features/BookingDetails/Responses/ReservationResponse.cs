using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyDubaiSearchApp.Application.Features.BookingDetails.Responses
{
    public class ReservationResponse
    {
        public Guid? UserId { get; set; }
        public bool ResponseStatus { get; set; }
        public string ResponseMessage { get; set; }
    }
}

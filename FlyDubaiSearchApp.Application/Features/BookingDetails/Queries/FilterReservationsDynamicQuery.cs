using FlyDubaiSearchApp.Application.Features.BookingDetails.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyDubaiSearchApp.Application.Features.BookingDetails.Queries
{
    public class FilterReservationsDynamicQuery : IRequest<List<ReservationHistoryDto>>
    {
        [Required(ErrorMessage = "Filter key is required")]
        public ReservationFilterKey FilterKey { get; set; }
        public string? FilterValue { get; set; }
        public ReservationSortBy SortOrder { get; set; } 
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

    }

}

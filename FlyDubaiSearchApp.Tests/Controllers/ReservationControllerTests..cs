using FlyDubaiSearchApp.API.Controllers;
using FlyDubaiSearchApp.Application.Common.Enum;
using FlyDubaiSearchApp.Application.Common.Extensions;
using FlyDubaiSearchApp.Application.Common.Responses;
using FlyDubaiSearchApp.Application.Features.BookingDetails;
using FlyDubaiSearchApp.Application.Features.BookingDetails.Queries;
using FlyDubaiSearchApp.Application.Features.BookingDetails.Responses;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FlyDubaiSearchApp.Tests.Controllers
{
    public class ReservationControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock;
        private readonly ReservationController _controller;

        public ReservationControllerTests()
        {
            _mediatorMock = new Mock<IMediator>();
            _controller = new ReservationController(_mediatorMock.Object);
        }

        [Fact]
        public async Task FilterReservations_ReturnsOkResult_()
        {
            // Arrange
            var query = new FilterReservationsDynamicQuery
            {
                FilterKey = ReservationFilterKey.HotelName,
                FilterValue = "ITC",
                SortBy = "",
                PageNumber = 1,
                PageSize = 10
            };

            var sampleData = new List<ReservationHistoryDto>
            {
                new ReservationHistoryDto
                {
                    Id = Guid.NewGuid(),
                    GuestName = "Navneet",
                    Email = "navneet@example.com",
                    HotelName = "ITC",
                    PhoneNumber = "1234567890",
                    Age = 30,
                    CheckinDate = DateTime.UtcNow.AddDays(1),
                    CheckoutDate = DateTime.UtcNow.AddDays(3),
                    BookingDate = DateTime.UtcNow
                }
            };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<FilterReservationsDynamicQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sampleData);

            // Act
            var result = await _controller.FilterReservations(query);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
        }
        [Fact]
        public async Task FilterReservations_ReturnsNo_Data()
        {
            // Arrange
            var query = new FilterReservationsDynamicQuery
            {
                FilterKey = ReservationFilterKey.HotelName,
                FilterValue = "Old"
            };
            var sampleData = new List<ReservationHistoryDto>();
            // Simulate controller throwing an exception
            _mediatorMock
                .Setup(m => m.Send(It.IsAny<FilterReservationsDynamicQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sampleData);

            // Act
            var result = await _controller.FilterReservations(query);
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task GetReservationHistory_ReturnsOkWithData()
        {
            // Arrange
            var sampleData = new List<ReservationHistoryDto>
    {
        new ReservationHistoryDto
        {
            Id = Guid.NewGuid(),
            GuestName = "Navneet",
            Email = "navneet@example.com",
            HotelName = "ITC",
            PhoneNumber = "1234567890",
            Age = 30,
            CheckinDate = DateTime.UtcNow.AddDays(1),
            CheckoutDate = DateTime.UtcNow.AddDays(3),
            BookingDate = DateTime.UtcNow
        }
    };

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetReservationHistoryQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(sampleData);

            // Act
            var result = await _controller.GetReservationHistory();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetReservationHistory_ReturnsNotFound()
        {
            // Arrange
            var emptyData = new List<ReservationHistoryDto>();

            _mediatorMock
                .Setup(m => m.Send(It.IsAny<GetReservationHistoryQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(emptyData);

            // Act
            var result = await _controller.GetReservationHistory();

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

    }
}

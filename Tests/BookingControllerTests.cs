using Xunit;
using BookingsApi.Models;
using BookingsApi.Services;
using System;
using BookingsApi.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace BookingsApi.Tests
{

    public class BookingControllerTests
    {
        [Fact]
        public void Cancel_Returns204()
        {
            var repo = new InMemoryBookingRepository();
            var svc = new BookingService(repo);
            var controller = new BookingsController(svc);

            var booking = svc.Create(new Booking
            {
                RoomId = 2,
                From = new DateTime(2025, 1, 2, 10, 0, 0),
                To = new DateTime(2025, 1, 2, 11, 0, 0)
            });

            var result = controller.Delete(booking.Id);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Cancel_NonExisting_Returns404()
        {
            var repo = new InMemoryBookingRepository();
            var svc = new BookingService(repo);
            var controller = new BookingsController(svc);

            var result = controller.Delete(999);
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
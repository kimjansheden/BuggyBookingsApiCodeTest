using Xunit;
using BookingsApi.Models;
using BookingsApi.Services;
using System;

namespace BookingsApi.Tests
{

    public class BookingServiceTests
    {
        [Fact]
        public void CreateBooking_RejectsOverlap()
        {
            var repo = new InMemoryBookingRepository();
            var svc = new BookingService(repo);

            svc.Create(new Booking
            {
                RoomId = 1,
                From = new DateTime(2025, 1, 1, 9, 0, 0),
                To = new DateTime(2025, 1, 1, 12, 0, 0)
            });

            Assert.Throws<InvalidOperationException>(() =>
                svc.Create(new Booking
                {
                    RoomId = 1,
                    From = new DateTime(2025, 1, 1, 11, 0, 0),
                    To = new DateTime(2025, 1, 1, 13, 0, 0)
                }));
        }

        [Fact]
        public void CreateBooking_AllowsTouchingIntervals()
        {
            var repo = new InMemoryBookingRepository();
            var svc = new BookingService(repo);

            var b1 = svc.Create(new Booking
            {
                RoomId = 3,
                From = new DateTime(2025, 1, 5, 0, 0, 0),
                To = new DateTime(2025, 1, 6, 0, 0, 0)
            });

            var b2 = svc.Create(new Booking
            {
                RoomId = 3,
                From = new DateTime(2025, 1, 4, 0, 0, 0),
                To = new DateTime(2025, 1, 5, 0, 0, 0)
            });

            Assert.Equal(b1.RoomId, b2.RoomId);
        }


        [Fact]
        public void Cancel_RemovesBooking()
        {
            var repo = new InMemoryBookingRepository();
            var svc = new BookingService(repo);

            var booking = svc.Create(new Booking
            {
                RoomId = 2,
                From = new DateTime(2025, 1, 2, 10, 0, 0),
                To = new DateTime(2025, 1, 2, 11, 0, 0)
            });

            var result = svc.Cancel(booking.Id);

            Assert.Null(svc.GetById(booking.Id));
            Assert.True(result);
        }

        [Fact]
        public void CancelNonExistingBooking_ReturnsFalse()
        {
            var repo = new InMemoryBookingRepository();
            var svc = new BookingService(repo);

            var result = svc.Cancel(999);

            Assert.False(result);
        }
    }
}

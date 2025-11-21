using Microsoft.EntityFrameworkCore;
using HotelBookingApi.Data;
using HotelBookingApi.Models;

namespace HotelBookingApi.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly HotelContext _ctx;
        public BookingRepository(HotelContext ctx) => _ctx = ctx;

        public Task<List<Booking>> GetAllAsync() => _ctx.Bookings.Include(b => b.Room).ToListAsync();

        public async Task<Booking> CreateAsync(Booking booking)
        {
            _ctx.Bookings.Add(booking);
            await _ctx.SaveChangesAsync();
            return booking;
        }

        public Task<List<Booking>> GetBookingsForRoomAsync(int roomId)
            => _ctx.Bookings.Where(b => b.RoomId == roomId).ToListAsync();
    }
}

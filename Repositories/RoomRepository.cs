using Microsoft.EntityFrameworkCore;
using HotelBookingApi.Data;
using HotelBookingApi.Models;

namespace HotelBookingApi.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly HotelContext _ctx;
        public RoomRepository(HotelContext ctx) => _ctx = ctx;

        public Task<List<Room>> GetAllAsync() => _ctx.Rooms.ToListAsync();

        public Task<List<Room>> GetAvailableAsync() => _ctx.Rooms.Where(r => r.IsAvailable).ToListAsync();

        public Task<Room?> GetByIdAsync(int id) => _ctx.Rooms.FirstOrDefaultAsync(r => r.Id == id);

        public async Task UpdateAsync(Room room)
        {
            _ctx.Rooms.Update(room);
            await _ctx.SaveChangesAsync();
        }
    }
}

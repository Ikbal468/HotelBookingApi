using HotelBookingApi.Models;

namespace HotelBookingApi.Repositories
{
    public interface IRoomRepository
    {
        Task<List<Room>> GetAllAsync();
        Task<List<Room>> GetAvailableAsync();
        Task<Room?> GetByIdAsync(int id);
        Task UpdateAsync(Room room);
    }
}

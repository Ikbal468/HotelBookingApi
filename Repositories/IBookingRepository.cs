using HotelBookingApi.Models;

namespace HotelBookingApi.Repositories
{
    public interface IBookingRepository
    {
        Task<List<Booking>> GetAllAsync();
        Task<Booking> CreateAsync(Booking booking);
        Task<List<Booking>> GetBookingsForRoomAsync(int roomId);
    }
}

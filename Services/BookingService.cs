using HotelBookingApi.Models;
using HotelBookingApi.Repositories;

namespace HotelBookingApi.Services
{
    public class BookingService
    {
        private readonly IRoomRepository _roomRepo;
        private readonly IBookingRepository _bookingRepo;

        public BookingService(IRoomRepository roomRepo, IBookingRepository bookingRepo)
        {
            _roomRepo = roomRepo;
            _bookingRepo = bookingRepo;
        }

        public Task<List<Room>> GetAllRoomsAsync() => _roomRepo.GetAllAsync();

        public Task<List<Room>> GetAvailableRoomsAsync() => _roomRepo.GetAvailableAsync();

        public Task<List<Booking>> GetAllBookingsAsync() => _bookingRepo.GetAllAsync();

        // Creates booking with validations:
        // - checkin < checkout
        // - room exists and currently available
        // - no overlapping booking for same room (bonus feature)
        public async Task<(bool Success, string? Error, Booking? Booking)> CreateBookingAsync(
            string guestName, int roomId, DateTime checkIn, DateTime checkOut)
        {
            if (string.IsNullOrWhiteSpace(guestName))
                return (false, "GuestName is required", null);

            if (checkOut <= checkIn)
                return (false, "CheckOutDate must be after CheckInDate", null);

            var room = await _roomRepo.GetByIdAsync(roomId);
            if (room == null) return (false, "Room not found", null);
            if (!room.IsAvailable) return (false, "Room is not available", null);

            // Bonus: check overlapping bookings for same room
            var existing = await _bookingRepo.GetBookingsForRoomAsync(roomId);
            bool overlaps = existing.Any(b => DatesOverlap(b.CheckInDate, b.CheckOutDate, checkIn, checkOut));
            if (overlaps)
                return (false, "Room already booked for overlapping dates", null);

            var booking = new Booking
            {
                GuestName = guestName,
                RoomId = roomId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut
            };

            var created = await _bookingRepo.CreateAsync(booking);

            // mark room not available (simple business rule in requirement)
            room.IsAvailable = false;
            await _roomRepo.UpdateAsync(room);

            return (true, null, created);
        }

        private bool DatesOverlap(DateTime existingStart, DateTime existingEnd, DateTime newStart, DateTime newEnd)
        {
            // Overlap if newStart < existingEnd && existingStart < newEnd
            return newStart < existingEnd && existingStart < newEnd;
        }
    }
}

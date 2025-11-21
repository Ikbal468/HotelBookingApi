using Microsoft.AspNetCore.Mvc;
using HotelBookingApi.Services;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly BookingService _bookingService;
        public RoomsController(BookingService bookingService) => _bookingService = bookingService;

        // GET /api/rooms -> returns only available rooms (per requirement "List all available rooms")
        [HttpGet]
        public async Task<IActionResult> GetAvailable()
        {
            var rooms = await _bookingService.GetAvailableRoomsAsync();
            return Ok(rooms);
        }

        // Optional: all rooms
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _bookingService.GetAllRoomsAsync();
            return Ok(rooms);
        }
    }
}

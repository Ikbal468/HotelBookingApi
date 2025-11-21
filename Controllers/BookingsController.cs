using Microsoft.AspNetCore.Mvc;
using HotelBookingApi.DTOs;
using HotelBookingApi.Services;

namespace HotelBookingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly BookingService _bookingService;
        public BookingsController(BookingService bookingService) => _bookingService = bookingService;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _bookingService.GetAllBookingsAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookingRequest req)
        {
            var (success, error, booking) = await _bookingService.CreateBookingAsync(
                req.GuestName, req.RoomId, req.CheckInDate, req.CheckOutDate);

            if (!success) return BadRequest(new { error });

            // Return created booking
            return CreatedAtAction(nameof(GetAll), new { id = booking!.Id }, booking);
        }
    }
}

using HotelBookingApi.Models;

namespace HotelBookingApi.Data
{
    public static class DbSeeder
    {
        public static void Seed(HotelContext ctx)
        {
            if (ctx.Rooms.Any()) return;

            var rooms = new List<Room>
            {
                new() { Id = 1, Name = "101", Type = "Single", IsAvailable = true },
                new() { Id = 2, Name = "102", Type = "Double", IsAvailable = true },
                new() { Id = 3, Name = "103", Type = "Single", IsAvailable = true },
                new() { Id = 4, Name = "201", Type = "Suite", IsAvailable = true },
                new() { Id = 5, Name = "202", Type = "Double", IsAvailable = true }
            };

            ctx.Rooms.AddRange(rooms);
            ctx.SaveChanges();
        }
    }
}

# Hotel Room Booking API

## Overview
Simple ASP.NET Core Web API to list available rooms, create bookings, and view bookings. Uses EF Core InMemory for persistence (suitable for the assessment).

## Features implemented
- GET `/api/rooms` — returns available rooms (per assignment).
- GET `/api/rooms/all` — returns all rooms (helper).
- GET `/api/bookings` — returns all bookings.
- POST `/api/bookings` — creates booking, validates dates, prevents booking if room not available, marks room unavailable.
- Bonus: prevents overlapping date bookings for same room (implemented).
- Dependency Injection used, controllers/services/repositories organized.
- Swagger enabled (Development).

## Tech
- .NET 8
- ASP.NET Core Web API
- EF Core InMemory
- xUnit for tests
- Swashbuckle (Swagger)

## How to run (local)
Requirements: .NET 8 SDK installed.

1. Clone repo
```bash
git clone <your-repo-url>
cd HotelBookingApi

2. Run the API
dotnet run


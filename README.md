# Hotel Booking API

Built with ASP.NET Core 10 and Entity Framework Core.

## How to Run
1. Clone the repository
2. Open in Visual Studio 2026
3. Press F5 to run
4. Navigate to /scalar/v1 for API testing   { used openapi / scalar ui for testing the api endpoints}

## API Endpoints
- GET /api/hotel/search?name={name} — Find hotel by name
- GET /api/hotel/{id}/available-rooms — Find available rooms
- POST /api/booking — Book a room
- GET /api/booking/{reference} — Get booking details
- POST /api/test/seed — Seed test data
- DELETE /api/test/reset — Reset data

## Technology
- ASP.NET Core 10
- Entity Framework Core In-Memory Database
- OpenAPI / Scalar UI
- Repository and Service pattern
- SOLID principles

## Design Decisions
- Repository pattern separates data access from business logic
- Service layer keeps controllers thin and focused
- In-Memory database for simplicity and easy testing
- Unique booking references auto generated using GUID
- Room availability checked by date overlap logic
- No double booking enforced in repository layer

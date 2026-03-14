using EventEase.Models;

namespace EventEase.Services
{
    public class EventService
    {
       public Task<List<Event>> GetEventsAsync() => Task.FromResult(
    new List<Event>
    {
        new Event { Id = 1, EventName = "Tech Summit 2025", EventDate = new DateTime(2025, 6, 15), Location = "San Francisco, CA", Description = "Join industry leaders for a full day of talks, workshops, and networking focused on the latest in enterprise technology.", Time = "9:00 AM - 5:00 PM", SeatsAvailable = 250 },
        new Event { Id = 2, EventName = "Leadership Workshop", EventDate = new DateTime(2025, 7, 20), Location = "New York, NY", Description = "A hands-on workshop designed to sharpen leadership skills for mid to senior level professionals.", Time = "10:00 AM - 3:00 PM", SeatsAvailable = 80 },
        new Event { Id = 3, EventName = "Product Design Sprint", EventDate = new DateTime(2025, 8, 5), Location = "Austin, TX", Description = "A collaborative sprint bringing together designers and product managers to solve real-world UX challenges.", Time = "9:00 AM - 6:00 PM", SeatsAvailable = 40 },
        new Event { Id = 4, EventName = "", EventDate = default, Location = "Location without a name" },
        new Event { Id = 5, EventName = "Event without a date", EventDate = default, Location = "Location without a date" }
    }.Where(e =>
        !string.IsNullOrWhiteSpace(e.EventName) &&
        e.EventDate != default &&
        !string.IsNullOrWhiteSpace(e.Location)
    ).ToList()
);
    }
}
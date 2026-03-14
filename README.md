# EventEase

A Blazor Web App for browsing and registering for corporate and social events. Built with .NET 10 and Blazor, this project was developed across three activities covering foundational setup, debugging and optimization, and advanced feature implementation.

---

## Features

- Browse upcoming events with name, date, and location
- View full event details
- Register for events with form validation
- Session tracking across pages
- Attendance tracker showing all registered events
- Graceful 404 handling for invalid routes

---

## Project Structure

```
EventEase/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor
│   │   ├── MainLayout.razor.css
│   │   ├── NavMenu.razor
│   │   └── NavMenu.razor.css
│   ├── Pages/
│   │   ├── Home.razor
│   │   ├── Home.razor.css
│   │   ├── EventDetails.razor
│   │   ├── EventDetails.razor.css
│   │   ├── Register.razor
│   │   ├── Register.razor.css
│   │   ├── Attendance.razor
│   │   ├── Attendance.razor.css
│   │   └── NotFound.razor
│   ├── Shared/
│   │   ├── EventCard.razor
│   │   └── EventCard.razor.css
│   ├── _Imports.razor
│   ├── App.razor
│   └── Routes.razor
├── Models/
│   └── Event.cs
├── Services/
│   ├── EventService.cs
│   └── SessionService.cs
├── wwwroot/
│   └── app.css
└── Program.cs
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A code editor (VS Code, Cursor, Visual Studio)

### Run the app

```bash
git clone https://github.com/your-username/EventEase.git
cd EventEase
dotnet run
```

Then open your browser at the localhost URL shown in the terminal.

---

## Pages

| Route            | Description                                  |
| ---------------- | -------------------------------------------- |
| `/`              | Event list — browse all upcoming events      |
| `/details/{id}`  | Event details for a specific event           |
| `/register/{id}` | Registration form for a specific event       |
| `/attendance`    | Attendance tracker showing registered events |

---

## Key Components

### EventCard

Displays event name, date, and location. Accepts parameters and falls back to safe placeholders if any value is missing.

### EventService

Returns a list of mock events asynchronously. Filters out any malformed event objects before they reach the UI.

### SessionService

Scoped service that tracks the current user's name, email, company, and which events they've registered for. Scoped per user to prevent session bleed between users.

---

## Data Model

```csharp
public class Event
{
    public int Id { get; set; }
    public string EventName { get; set; }
    public DateTime EventDate { get; set; }
    public string Location { get; set; }
    public string Description { get; set; }
    public string Time { get; set; }
    public int SeatsAvailable { get; set; }
}
```

---

## Development Notes

- All styles are written in scoped `.razor.css` files alongside their components
- Global styles (body, reset, layout) live in `wwwroot/app.css`
- Bootstrap is not used — all CSS is custom
- `SessionService` is registered as `AddScoped` to ensure per-user state isolation
- `EventService` is registered as `AddSingleton` since it serves read-only data

---

## Built With

- [.NET 10](https://dotnet.microsoft.com/)
- [Blazor Web App](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- Custom CSS (no frameworks)

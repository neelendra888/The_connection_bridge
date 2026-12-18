# The Connection Bridge: Family Safety & Student Monitoring Platform

> Real-time location sharing, emergency SOS and safety alerts for parents and students.

The Connection Bridge is a full-stack web app that links **parents** and **students** through a secure invite code. Students can share their location, trigger an **emergency SOS** and automatically alert parents when the phone battery is low. Parents get in-app notifications and can track the student's recent locations on an interactive map.

## Screenshots
<img width="1920" height="1080" alt="Screenshot (223)" src="https://github.com/user-attachments/assets/9922ade7-4f6f-4ec1-ba85-a0a751268e06" />
<img width="1920" height="1080" alt="Screenshot (220)" src="https://github.com/user-attachments/assets/e9d4bec0-57e0-4d73-b6a2-2cdac97b1f5b" />
<img width="1920" height="1080" alt="Screenshot (217)" src="https://github.com/user-attachments/assets/e263dcd1-d0f6-48e4-85b6-923eb3b76313" />
<img width="1920" height="1080" alt="Screenshot (215)" src="https://github.com/user-attachments/assets/f93fa7d8-f9f1-44cf-934c-f265b315636e" />
<img width="1920" height="1080" alt="Screenshot (214)" src="https://github.com/user-attachments/assets/3f4accba-e97d-4b23-8fe8-23a8a98a0c9c" />
<img width="1920" height="1080" alt="Screenshot (213)" src="https://github.com/user-attachments/assets/58e5d7bf-7bf1-4ad4-9686-3ce71248aa24" />
<img width="1920" height="1080" alt="Screenshot (212)" src="https://github.com/user-attachments/assets/fb1de439-dc5e-42f3-afd8-4edf0b4da67e" />
<img width="1920" height="1080" alt="Screenshot (211)" src="https://github.com/user-attachments/assets/3097b689-e4f9-411d-bad2-9d7693af77ca" />



## Features

- Role-based authentication for **Parent** and **Student** accounts
- Secure **parent-student linking** with a unique 6-character invite code
- Location sharing with **Google Places Autocomplete** and map preview
- **Location history** of the last 20 locations on a dark-themed Google Map with route line and markers
- **One-tap Emergency SOS** with a 5-second cancel window; the parent gets the student's last known location
- **Low-battery alert** (20% or below, not charging) using the browser Battery Status API, with a 30-minute cooldown to avoid duplicates
- Parent dashboard with invite code, linked students, recent activity and unread notifications
- Notification centre with read tracking, plus an activity log
- Structured logging with daily rolling log files

## Security

- Passwords hashed with **BCrypt** (work factor 12)
- **CSRF protection** with anti-forgery tokens on state-changing requests
- **HttpOnly session cookies** with a 30-minute idle timeout
- Role checks on protected actions (parent-only and student-only pages)
- Logging with **Serilog** (daily rolling files, 7-day retention)
- API keys are kept out of the repository (placeholders in `appsettings.json`, real values in User Secrets)

## Tech Stack

- **Backend:** ASP.NET Core 8 MVC, C#
- **Database:** SQL Server (Express) with Entity Framework Core 8
- **Frontend:** Razor Views, HTML5, CSS3, Vanilla JavaScript
- **APIs:** Google Maps JavaScript API, Google Places Autocomplete API, Browser Battery Status API
- **Security and logging:** BCrypt.Net-Next, ASP.NET Core Session and Anti-Forgery, Serilog

## How It Works

1. A parent registers and receives a unique invite code.
2. A student registers using that code, which links both accounts.
3. The student shares a location, which is saved and creates a notification for the parent.
4. In an emergency, the student taps SOS; after the 5-second countdown the parent is alerted with the last known location.
5. If the battery falls to 20% or below, the parent is notified automatically.
6. The parent views alerts, summary numbers and the student's location trail on the map.

## Database

Tables: `Users`, `Locations`, `Activities`, `Notifications`

## Project Structure

| Controller | Purpose |
|---|---|
| `AuthController` | Login, parent and student registration, logout |
| `StudentController` | Student dashboard, location update, SOS, battery alert |
| `ParentController` | Parent dashboard and linked students |
| `LocationController` | Location history, live tracking map, student overview |
| `DashboardController` | Role-based summary metrics |
| `NotificationController` | Notification list, mark read, mark all read |

## Getting Started

**Requirements:** .NET 8 SDK, SQL Server Express, Visual Studio 2022 (optional), a Google Maps API key

1. Clone the repository
   ```bash
   git clone https://github.com/neelendra888/The_connection_bridge.git
   cd The_connection_bridge/The_connection_bridge
   ```
2. Add your keys. In `appsettings.json` set:
   - `ConnectionStrings:DefaultConnection`: your SQL Server connection string
   - `GoogleMaps:ApiKey`: your Google Maps API key (enable **Maps JavaScript API** and **Places API** in Google Cloud Console)

   Tip: to keep the key out of Git, use User Secrets instead (Visual Studio: right-click the project > Manage User Secrets).
3. Create the database
   ```bash
   dotnet ef database update
   ```
4. Run the app
   ```bash
   dotnet run
   ```
5. Open the URL shown in the console. Register a parent account first, then a student account using the parent's invite code.

> Location sharing and the Battery Status API work best in Chrome or Edge over HTTPS.

## Future Improvements

- Continuous background GPS tracking with SignalR for live marker movement
- Geofencing and safe zones with arrival and departure alerts
- SMS, email and push notifications (Twilio, SMTP, Web Push) so alerts reach parents even when the browser is closed
- Mobile companion app (.NET MAUI or Flutter)

## Author

**Neelendra Singh**, .NET Full Stack Developer
[LinkedIn](https://www.linkedin.com/in/neelendra-singh-7159a8400/) | [GitHub](https://github.com/neelendra888)

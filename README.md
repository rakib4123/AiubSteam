<div align="center">

<img src="docs/aiub_steam_logo.png" alt="AIUB STEAM" width="440"/>

# AIUB STEAM

**Where Leaders Are Created**

A desktop University Portal for AIUB (American International University-Bangladesh) — built with C# and Windows Forms.

![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white)
![Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D6?logo=windows&logoColor=white)
![Database](https://img.shields.io/badge/Database-SQL%20Server%20LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green)

</div>

---

## 📖 Overview

AIUB STEAM recreates a university portal experience as a Windows desktop app. Students and faculty register and log in, manage their profile, pre-register for courses, upload and retrieve assignments, handle grades, join channels and video conferences, browse a library, and track events on a calendar. A separate admin console manages account approvals and channels.

## 📸 Screenshot

<div align="center">

![AIUB STEAM Home](docs/home.png)

</div>

> _To display the screenshot on GitHub, save your home-screen image as `docs/home.png` (see [Adding the screenshot](#-adding-the-screenshot))._

## ✨ Features

- **Role-based accounts** — Student, Faculty, and Admin, each with its own dashboard.
- **Registration with email OTP** — input validation (ID format, phone, email, date of birth) and a one-time verification code.
- **Admin console** — live counts of registered/pending users, an approval queue ("Under Review"), and channel management.
- **Academics** — course pre-registration, assignment upload & retrieval, grade upload.
- **Collaboration** — channels/chat, a Google Meet launcher, a library, and a calendar with reminders.
- **Modern, dynamic UI** — AIUB navy/red/gold theme, flat rounded buttons with hover effects, soft card shadows, fade + slide screen transitions, responsive scaling, and an animated splash screen.

## 🛠 Tech Stack

| Area | Technology |
|------|-----------|
| Language | C# |
| UI | Windows Forms (WinForms) |
| Framework | .NET Framework 4.7.2 |
| Database | SQL Server LocalDB (`AiubSteam.mdf`) |
| Packages | Newtonsoft.Json |
| IDE | Visual Studio 2022 |

## 📋 Prerequisites

- **Windows 10 or 11**
- **[Visual Studio 2022](https://visualstudio.microsoft.com/)** with the **.NET desktop development** workload
- **SQL Server Express LocalDB** (installed automatically with that workload)

## ⬇️ Download

**Option A — Clone with Git**

```bash
git clone https://github.com/<your-username>/AiubSteam.git
```

**Option B — Download ZIP**

On the GitHub page, click **Code ▸ Download ZIP**, then extract it.

## 🚀 Run

1. Open **`AiubSteam.sln`** in Visual Studio 2022.
2. Right-click the solution in Solution Explorer → **Restore NuGet Packages**.
3. Press **F5** (or click ▶ **Start**) to build and run.

That's it — the database is created automatically on first run (see [Database](#-database)).

## 🔑 Default Login

A generic demo student account is created automatically on first launch:

| Role | Username / ID | Password |
|------|---------------|----------|
| Student (demo) | `00-00000-0` | `demo1234` |
| Admin | `Admin` | `Admin` |

New Student/Faculty accounts you register start as **Pending** and must be approved from the Admin console under **Under Review**.

## 🗄 Database

The database file (`AiubSteam/DataBase/AiubSteam.mdf`) is **not** committed to the repository — committing binary databases is bad practice. You don't need to do anything:

- On first run, the app automatically creates the LocalDB database and **all required tables** (users, channels, courses, assignments, submissions, registrations, messages, semesters) if they're missing, and seeds a few sample courses.
- The schema is also provided as plain SQL at `AiubSteam/DataBase/dbo.AiubSteam.sql` if you'd like to create it manually.

## ✉️ Email (optional)

Registration and password reset can send a one-time code by email. This is **optional** — login and everything else work without it.

To enable it, open `AiubSteam/App.config` and set a Gmail **App Password**:

```xml
<add key="SmtpUser" value="your-address@gmail.com" />
<add key="SmtpPassword" value="your-gmail-app-password" />
```

> Create an App Password at **Google Account → Security → App passwords**. Never commit real credentials to a public repository.

## 📁 Project Structure

```
AiubSteam/                      # repository root
├── AiubSteam.sln              # Visual Studio solution
├── README.md
├── LICENSE
├── docs/
│   ├── aiub_steam_logo.png     # Logo used in this README
│   └── home.png                # App screenshot used in this README
└── AiubSteam/                 # project folder
    ├── *.cs / *.Designer.cs    # WinForms screens (Login, Home, dashboards, …)
    ├── Theme.cs                # Central UI theme + animations
    ├── DbHelper.cs             # Portable connection string
    ├── DbInitializer.cs        # Auto-creates the DB/table on first run
    ├── Seeder.cs               # Seeds the demo account
    ├── App.config              # Connection string + email settings
    └── DataBase/
        └── dbo.AiubSteam.sql    # Table schema
```

## 🖼 Adding the screenshot

1. Take a screenshot of the running app (the Home screen works well).
2. Save it as **`docs/home.png`** in the project folder.
3. Commit it — GitHub will then render it in the [Screenshot](#-screenshot) section above.

## ⚠️ Security Notes

This began as a university course project; a few things are intentionally simple and should be hardened before any real-world use:

- **Passwords are stored in plain text** — hash them (e.g. BCrypt) for production.
- The Admin login is a hardcoded `Admin` / `Admin`.
- If you ever commit real SMTP credentials, treat them as compromised and revoke them — never publish secrets in a public repository.

## 📄 License

Released under the [MIT License](LICENSE).

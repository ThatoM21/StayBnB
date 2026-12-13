<h1 align="center">🏡 StayBnB</h1>

<p align="center">
  <b>A vacation-rental platform for South Africa 🇿🇦 — browse stays, book getaways, host your space.</b>
</p>

<p align="center">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="ASP.NET Core MVC" src="https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="EF Core" src="https://img.shields.io/badge/EF%20Core-8.0.11-68217A?style=for-the-badge&logo=nuget&logoColor=white" />
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" />
  <img alt="Bootstrap" src="https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white" />
</p>

---

**StayBnB** is a vacation-rental web application (Airbnb-style) built with **ASP.NET Core MVC** and **SQL Server**. Guests can browse South African properties, view details, and make booking requests; hosts apply to list properties and manage booking requests; admins review host applications and moderate the platform.

> 💰 Prices are shown in South African Rand (ZAR), and the seeded sample listings are located across South Africa (e.g. Soweto, Pretoria, Cape Town area, Karoo, Wild Coast).

---

## 📑 Table of Contents

- [✨ Features](#-features)
- [💻 Tech Stack](#-tech-stack)
- [📋 Prerequisites](#-prerequisites)
- [🚀 Getting Started](#-getting-started)
- [🔑 Default Accounts & Roles](#-default-accounts--roles)
- [🔄 How It Works](#-how-it-works)
- [📁 Project Structure](#-project-structure)
- [🔧 Configuration](#-configuration)
- [🧱 Database Overview](#-database-overview)
- [🧯 Troubleshooting](#-troubleshooting)
- [📝 Notes](#-notes)
- [🔗 Repository](#-repository)

---

## ✨ Features

### 👤 For Guests
- 🏠 Browse all listed properties on the home page (`Home/Index`)
- 🖼️ View property details and photo gallery (`Properties/Details`)
- 📅 Create a booking request with check-in / check-out dates (`Bookings/Book`)
  - 🧾 Total price = nights × price per night + R 300 cleaning fee + R 372 service fee
  - 💳 A `Payment` record (status `Pending`) and a notification to the host are created automatically
- 📋 View your bookings (`Bookings/MyBookings`)
- 🪪 Upload an ID/passport document for verification once a booking is approved (`Bookings/UploadDocument`, stored in `wwwroot/uploads/documents/`)

### 🏡 For Hosts
- 📝 Apply to become a host by submitting a property (title, description, address, price per night, and a property image) (`Host/Apply`)
  - 📤 Uploaded images are saved to `wwwroot/uploads/` and served as `/uploads/<file>`
- ⏳ Track application status (`Host/Status`)
- 🏡 View your properties (`Host/Dashboard`)
- ✅ Review incoming booking requests and approve/reject them (`Host/BookingRequests`, `Host/UpdateBooking`)

### 👑 For Admins / SuperAdmins
- 📊 Admin dashboard with counts of users, pending applications, properties, bookings, and recent activity logs (`Admin/Dashboard`)
- 🧐 Review host applications — approving promotes the user from `Guest` to `Host` (`Admin/HostRequests`, `Admin/ReviewApplication`)
- 🗒️ View activity logs (`Admin/ActivityLogs`)
- 👑 **SuperAdmin only:** list all users and promote a `Guest` to `Admin` (`Admin/Users`, `Admin/PromoteToAdmin`)

### 🔐 For All Signed-In Users
- 🔑 Register / login / logout with ASP.NET Core Identity (`Account/Register`, `Account/Login`, `Account/Logout`)
- 💬 Send and view messages by email address (`Messages/Index`, `Messages/Send`)
- 🔔 Notifications (booking updates, host application decisions, document uploads) are stored in the database

### 🧩 Data Model
See [Database Overview](#-database-overview). The project also includes models for reviews, wishlist items, amenities, check-in processes, guest check-ins/documents, payments, messages, notifications, and activity logs, all managed through Entity Framework Core.

---

## 💻 Tech Stack

| Component | Technology / Version |
|---|---|
| ⚙️ Framework | ASP.NET Core MVC — **.NET 8.0** (`net8.0`) |
| 🔤 Language | C# (nullable + implicit usings enabled) |
| 🗃️ ORM | Entity Framework Core **8.0.11** (`Microsoft.EntityFrameworkCore.SqlServer`, `.Tools`) |
| 🗄️ Database | SQL Server (LocalDB by default — see connection string below) |
| 🔐 Authentication / Authorization | ASP.NET Core Identity (`Microsoft.AspNetCore.Identity.EntityFrameworkCore` 8.0.11) |
| 🖥️ Views | Razor (`.cshtml`) with MVC Tag Helpers |
| 🎨 Frontend | Bootstrap 5.3 + Bootstrap Icons (via CDN in `_Layout.cshtml`, with local copies under `wwwroot/lib/`), jQuery + jQuery Validation (local under `wwwroot/lib/`), custom CSS in `wwwroot/css/site.css` |
| 📦 Solution | `StayBnB.sln` (Visual Studio 2022 format) containing a single project: `StayBnB/StayBnB.csproj` |

> ℹ️ There is no test project, no Docker setup, and no Node/npm build step in this repository.

---

## 📋 Prerequisites

Before you start, make sure you have:

1. **.NET 8 SDK** — verify with:
   ```bash
   dotnet --version   # should report an 8.x version
   ```
   Download: https://dotnet.microsoft.com/download/dotnet/8.0

2. **SQL Server with LocalDB** (used by the default connection string), e.g.:
   - Visual Studio 2022 (includes LocalDB), **or**
   - SQL Server Express / LocalDB installed separately

   > 💡 If you use a different SQL Server instance, update the connection string in `StayBnB/appsettings.json` (see [Configuration](#-configuration)).

3. **Entity Framework Core CLI tools** (version matching the project packages, 8.0.11) — install once:
   ```bash
   dotnet tool install --global dotnet-ef --version 8.0.11
   ```
   > 💡 If you prefer Visual Studio, you can use the Package Manager Console instead of the CLI commands below (`Update-Database`).

---

## 🚀 Getting Started

### 📥 1. Clone the repository

```bash
git clone https://github.com/ThatoM21/StayBnB.git
cd StayBnB
```

### 🔧 2. (Optional) Check the connection string

Open `StayBnB/appsettings.json` and confirm the connection string matches your SQL Server instance. The default is:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=StaybnbDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

This creates/uses a database named **`StaybnbDb`** on your LocalDB instance. Change `Server=...` if you use a named instance or a remote server.

### 🧰 3. Create the database and apply migrations

The project ships with a single EF Core migration (`StayBnB/Migrations/20261023150620_FixGuestCheckInCascade.cs`) that creates all tables (Identity tables + application tables).

From the **project folder**:

```bash
cd StayBnB
dotnet restore
dotnet ef database update
```

Or from the **repository root**:

```bash
dotnet ef database update --project StayBnB/StayBnB.csproj --startup-project StayBnB/StayBnB.csproj
```

> ⚠️ **Important:** Run this step *before* the first `dotnet run`. On startup the app automatically seeds roles, the SuperAdmin user, and sample properties (see below), and seeding requires the database schema to exist.

**Visual Studio alternative:** open `StayBnB.sln`, open Package Manager Console, and run:
```powershell
Update-Database
```

### 🏃 4. Run the application

From the project folder:

```bash
dotnet run --launch-profile https
```

Or from the repository root:

```bash
dotnet run --project StayBnB/StayBnB.csproj --launch-profile https
```

Launch profiles are defined in `StayBnB/Properties/launchSettings.json`:

| Profile | URL |
|---|---|
| `https` (default) | https://localhost:7164 (and http://localhost:5173) |
| `http` | http://localhost:5173 |
| `IIS Express` | http://localhost:30765 (SSL 44387) |

Open **https://localhost:7164** in your browser. You should see the home page with a grid of seeded South African properties. 🎉

> ⏳ The first run may take a moment while the app seeds data (see next step). If you see a database connection error, check the [troubleshooting](#-troubleshooting) section below.

### 🌱 5. What happens on first startup (automatic seeding)

`Program.cs` calls `RoleSeeder.SeedRolesAndSuperAdmin` on every startup. It:

1. 🎭 Creates the roles **Guest**, **Host**, **Admin**, **SuperAdmin** if they don't exist.
2. 👑 Creates the SuperAdmin user (see credentials below) if it doesn't exist.
3. 🏘️ Seeds **45+ sample properties** (with Unsplash images) owned by the SuperAdmin user if fewer than 45 properties exist.

✅ No manual seeding step is required.

---

## 🔑 Default Accounts & Roles

| Role | How to get it | Notes |
|---|---|---|
| 👑 **SuperAdmin** | Seeded automatically | See credentials below. Can access Admin dashboard, user management, and promote Guests to Admin. |
| 🛡️ **Admin** | Promoted by a SuperAdmin (`Admin/Users` → Promote) | Can access Admin dashboard and review host applications. |
| 🏘️ **Host** | Approved by an Admin (`Admin/HostRequests` → Approve) | Can manage own properties and booking requests. |
| 👤 **Guest** | Assigned automatically on registration | Default role for every new account. Can browse, book, message, and apply to become a host. |

### 🔐 Seeded SuperAdmin account

| Field | Value |
|---|---|
| 📧 Email / Username | `superadmin@staybnb.local` |
| 🔑 Password | `Staybnb123!` |

> ⚠️ These credentials are hardcoded in `StayBnB/Data/RoleSeeder.cs` for development/demo purposes. **Change them before deploying anywhere public.**

### 📝 Registering a new account

Go to **Register**, enter first name, last name, email, and a password (minimum 6 characters — see [Configuration](#-configuration)), and you will be signed in automatically as a **Guest**. 🎈

---

## 🔄 How It Works

### 🧳 Guest journey
1. 📝 Register → you become a `Guest`.
2. 🔍 Browse properties on the home page → open a property's **Details** page.
3. 📅 Pick check-in/check-out dates and number of guests → **Reserve**.
   - 🧾 The booking is created with status `Pending`, a `Pending` payment record is created, and the host is notified.
4. 📋 Track the booking under **My Bookings**. Once the host approves it, upload your ID/passport document for verification. 🪪

### 🏠 Host journey
1. 📝 As a Guest, go to **Become a Host** (`Host/Apply`) and submit a property with an image.
2. ⏳ Your application appears as `Pending` under **Host Application Status**.
3. ✅ An Admin approves it under **Admin → Host Requests** — your role changes from `Guest` to `Host` and you receive a notification.
4. 🏘️ As a Host, use **Host Dashboard** to see your properties and **Booking Requests** to approve/reject guest bookings.

### 👑 Admin journey
1. 📊 Sign in as SuperAdmin (or an Admin) → **Admin Dashboard** shows platform stats and recent activity.
2. 🧐 Review pending host applications under **Host Requests** and Approve/Reject them.
3. 👑 (SuperAdmin only) Manage users under **Users** and promote Guests to Admins.

### 💬 Messaging & notifications
- ✉️ Any signed-in user can send a message to another user by email address via **Messages**.
- 🔔 Key events (new booking, booking status change, host application decision, document upload) create notifications stored in the `Notifications` table.

---

## 📁 Project Structure

```
StayBnB/                          ← Repository root
├── StayBnB.sln                   ← Visual Studio solution (single project)
└── StayBnB/                      ← ASP.NET Core MVC project
    ├── Controllers/
    │   ├── AccountController.cs      Register / Login / Logout / AccessDenied
    │   ├── AdminController.cs        Admin dashboard, host requests, users, activity logs
    │   ├── BookingsController.cs     My bookings, create booking, upload verification document
    │   ├── HomeController.cs         Home page (property listing)
    │   ├── HostController.cs         Host application, host dashboard, booking requests
    │   ├── MessageController.cs      Messages (listed as MessagesController)
    │   └── PropertiesController.cs   Property details + booking form
    ├── Data/
    │   ├── ApplicationDbContext.cs   EF Core DbContext (Identity + app DbSets)
    │   └── RoleSeeder.cs             Seeds roles, SuperAdmin user, sample properties
    ├── Migrations/
    │   └── 20261023150620_FixGuestCheckInCascade.cs   Initial schema migration
    ├── Models/                         EF Core entities (see Database Overview)
    ├── ViewModels/                     Booking, HostApplication, Login, Register view models
    ├── Views/
    │   ├── Account/  Admin/  Bookings/  Home/  Host/
    │   ├── Messages/  Notifications/  Properties/  Shared/
    │   ├── _ViewImports.cshtml  _ViewStart.cshtml
    ├── wwwroot/
    │   ├── css/site.css  js/site.js  favicon.ico
    │   ├── lib/                      Bootstrap, jQuery, validation (local copies)
    │   └── uploads/                  Uploaded property images (+ uploads/documents/ for guest documents)
    ├── Properties/launchSettings.json
    ├── Program.cs                    DI, Identity, cookie config, seeding on startup
    ├── appsettings.json              Connection string + logging
    ├── appsettings.Development.json  Development logging overrides
    └── StayBnB.csproj                Project file (.NET 8, EF Core 8.0.11 packages)
```

---

## 🔧 Configuration

### 🔌 Connection string (`StayBnB/appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=StaybnbDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

- 🖧 For a named SQL Server instance, change `Server=(localdb)\\MSSQLLocalDB` accordingly (e.g. `Server=localhost\\SQLEXPRESS`).
- 🔒 For production, prefer [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) or environment variables over committing connection strings:
  ```bash
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your connection string>" --project StayBnB/StayBnB.csproj
  ```

### 🔐 Identity / password policy (`StayBnB/Program.cs`)

- 📏 Minimum password length: **6**
- 🔓 No required digit, uppercase, or special character
- 🚪 Login page: `/Account/Login` · Access denied page: `/Account/AccessDenied`

### 🌐 Ports (`StayBnB/Properties/launchSettings.json`)

- 🔒 `https` profile: **https://localhost:7164** (+ http://localhost:5173)
- 🔓 `http` profile: **http://localhost:5173**

### 📤 File uploads

- 🏠 Host property images → `StayBnB/wwwroot/uploads/` (served at `/uploads/<filename>`)
- 🪪 Guest verification documents → `StayBnB/wwwroot/uploads/documents/`
- 🪄 Both folders are created automatically at runtime if they don't exist.

---

## 🧱 Database Overview

**SQL Server** · Database name (default): **`StaybnbDb`** · ORM: **EF Core 8.0.11** 🧱

The `ApplicationDbContext` (`StayBnB/Data/ApplicationDbContext.cs`) extends `IdentityDbContext<ApplicationUser>` and exposes the following `DbSet`s:

| Table | Model | Purpose |
|---|---|---|
| `AspNetUsers` (+ Identity tables) | `ApplicationUser` | Users with first/last name, profile picture URL, created date |
| `HostProperties` | `HostProperty` | Listings (title, description, price/night, address, host) |
| `PropertyImages` | `PropertyImage` | Images per property (URL or `/uploads/...` path) |
| `HostApplications` | `HostApplication` | Host applications (`Pending` / `Approved` / `Rejected`) |
| `Bookings` | `Booking` | Bookings (`Pending` / `Approved` / `Rejected`) with total price |
| `Payments` | `Payment` | Payment per booking (`Pending` by default) |
| `Reviews` | `Review` | 1–5 star reviews with comments |
| `Amenities` | `Amenity` | Property amenities |
| `WishlistItems` | `WishlistItem` | User wishlist entries |
| `CheckInProcesses` | `CheckInProcess` | Per-property check-in steps (JSON) |
| `GuestCheckIns` | `GuestCheckIn` | Guest check-in per booking |
| `GuestDocuments` | `GuestDocument` | Uploaded ID/passport documents |
| `Messages` | `Message` | User-to-user messages |
| `Notifications` | `Notification` | In-app notifications |
| `ActivityLogs` | `ActivityLog` | Audit log of user/admin actions |

💵 Money columns (`PricePerNight`, `TotalPrice`, `Amount`) use `decimal(18,2)`. Several relationships are configured with `DeleteBehavior.Restrict` to prevent unintended cascade deletes (see `OnModelCreating` in `ApplicationDbContext.cs`).

🔍 To inspect the database, use SQL Server Management Studio / Azure Data Studio, or:
```bash
dotnet ef dbcontext list   # from the StayBnB/ folder
```

---

## 🧯 Troubleshooting

| Problem | Fix |
|---|---|
| ❌ `dotnet: command not found` | Install the .NET 8 SDK and restart your terminal. |
| ❌ `dotnet ef: command not found` | Install the tools: `dotnet tool install --global dotnet-ef --version 8.0.11` (restart terminal afterwards). |
| 🔌 Database connection error on startup (e.g. `A network-related or instance-specific error`) | Ensure SQL Server LocalDB is installed/running, and that the `Server=` part of the connection string in `appsettings.json` matches your instance. |
| 🌱 Seeding fails / `Invalid object name` errors on first run | Run `dotnet ef database update` **before** `dotnet run` so the schema exists for the startup seeder. |
| 🚧 Port already in use (e.g. 7164/5173) | Stop the other process, or run with a different profile: `dotnet run --launch-profile http` or `--urls http://localhost:5000`. |
| 👑 Login as SuperAdmin fails | Make sure the app started successfully at least once (seeding runs on startup) and that the database was migrated first. Credentials: `superadmin@staybnb.local` / `Staybnb123!`. |
| 🏘️ Sample properties not showing | Seeding only runs when fewer than 45 properties exist. Check that startup completed without errors, then refresh the home page. |
| 🖼️ Uploaded images not visible | Check `StayBnB/wwwroot/uploads/` — images are saved there and referenced as `/uploads/<filename>`. |
| 🚫 `AccessDenied` page after login | Your role doesn't allow that area (e.g. Admin pages require `Admin`/`SuperAdmin`). Register as a Guest first, or sign in with the SuperAdmin account. |

---

## 📝 Notes

- 🧪 This is a development/demo project. The seeded SuperAdmin credentials and sample data are intended for local development only — change them and remove/adjust seeding before any production use.
- 🚫 There is currently no automated test suite, CI pipeline, or Docker configuration in the repository.
- 📄 No license file is included in the repository yet.

---

## 🔗 Repository

<p align="center">
  <a href="https://github.com/ThatoM21/StayBnB">
    <img alt="GitHub" src="https://img.shields.io/badge/GitHub-ThatoM21%2FStayBnB-181717?style=for-the-badge&logo=github&logoColor=white" />
  </a>
</p>

<p align="center">
  Made with ❤️ in South Africa 🇿🇦
</p>

# Pato Restaurant Management System

A full-stack **ASP.NET Core MVC** web application built as a **final project for ITI (Information Technology Institute)** for managing a restaurant's public storefront and administrative operations. Developed with **Entity Framework Core**, **ASP.NET Core Identity**, and a **Repository & Service Layer** architecture.

---

## Features

### Public Website
- **Home Page**: Hero showcase, featured menu highlights, upcoming events, latest blog posts, customer reviews with an inline submission form, and quick reservation access.
- **Menu & Dish Details**: Categorized menu browsing with dedicated dish detail pages (pricing, chef's special badge, availability status, and category info).
- **Table Reservations**: Online reservation booking form with date, time, guest count, and contact validation.
- **Gallery**: Filterable photo gallery across Menu items, Events, and Blogs.
- **Blog & Events**: Listing pages and full detail views for articles and restaurant events.
- **Contact**: Customer inquiry form connected directly to the admin messages inbox.
- **User Accounts**: Registration, login, logout, password change, profile management, and a personal dashboard to view, edit, cancel, or reorder reservations, and manage submitted reviews and messages.

### Admin Dashboard
- **Dashboard Overview**: Summary cards for reservations, order/status counts, upcoming events, and quick navigation.
- **Menu & Categories**: Full CRUD for menu items and categories, including availability and special flags.
- **Reservations Management**: Review bookings, assign available tables, and confirm, complete, or cancel reservations.
- **Tables Management**: Full CRUD for tables, capacities, and availability tracking.
- **Users & Staff**: Manage accounts, roles (Admin, Employee, Customer), filtering/search, and staff records with shift info.
- **Content & Engagement**: Manage blog posts, events, customer reviews, and contact messages with read/replied statuses.

---

## Tech Stack
- **Backend**: ASP.NET Core MVC, C#
- **Data Access**: Entity Framework Core, SQL Server
- **Authentication & Authorization**: ASP.NET Core Identity (role-based access)
- **Architecture**: Repository Pattern & Service Layer, ViewModels
- **Frontend**: Razor Views, Bootstrap 5, jQuery, DataTables, Font Awesome, Swiper, GLightbox, Flatpickr, custom stylesheet (`wwwroot/css/custom.css`)

---

## Project Structure

```text
PatoRestuarant/
├── Context/           # Entity Framework DbContext
├── Controllers/       # Public & Admin MVC controllers
├── Migrations/        # EF Core database migrations
├── Models/            # Entities & ViewModels
├── Repositories/      # Data access layer (interfaces & implementations)
├── Services/          # Business logic layer (interfaces & implementations)
├── Views/             # Razor views & shared layouts
└── wwwroot/           # Static assets, vendor libraries & custom.css
```

---

## Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, or full instance)
- EF Core CLI (`dotnet tool install --global dotnet-ef`)
- Visual Studio 2022 or VS Code

### Setup
1. Clone the repository:
   ```bash
   git clone https://github.com/mariamashraf-fs/PatoRestaurantManagementSystem.git
   cd PatoRestaurantManagementSystem
   ```
2. Move into the project folder (the one containing the `.csproj` file):
   ```bash
   cd PatoRestuarant
   ```
3. Update the connection string in `appsettings.json` to match your SQL Server instance.
4. Apply the migrations and run:
   ```bash
   dotnet ef database update
   dotnet run
   ```

---

## Admin Access
A default admin account is configured in the project for local testing only.

---

## Author
**Mariam Ashraf** — [GitHub](https://github.com/mariamashraf-fs)  
*Final Project — Information Technology Institute (ITI)*

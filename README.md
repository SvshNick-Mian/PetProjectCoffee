# PetProjectCoffee (In Progress)

A backend Web API for a coffee shop application built with **Clean Architecture** principles. 
Currently, the project implements product catalog management and user authentication.

## 🛠 Tech Stack
* **Framework:** .NET / ASP.NET Core Web API
* **Database:** PostgreSQL + Entity Framework Core
* **Authentication:** JWT (JSON Web Tokens) + PasswordHasher
* **Architecture:** Clean Architecture (Domain, Application, Infrastructure, WebAPI)
* **API Documentation:** Swagger / OpenAPI

## ✅ Implemented Features
* **Authentication & Users:**
  * User registration with secure password hashing.
  * User login with JWT token generation.
  * Endpoint protection using role-based and policy-based authorization (`[Authorize]`).
* **Product Management:**
  * Full CRUD operations (Create, Read, Update, Delete) for menu items.
  * Optimized database queries using EF Core projections and DTO mapping.
* **Infrastructure & Security:**
  * Database migrations and entity configurations via Fluent API.
  * Sensitive configuration data (connection strings, JWT keys) isolated using .NET User Secrets.

## Roadmap
* [ ] Shopping cart and order checkout flow (`Orders`).
* [ ] User balance top-up and balance-based order payments.
* [ ] Cumulative loyalty discount system based on total spending.
* [ ] Global exception handling and input DTO validation.
* [ ] Unit tests for core business logic.

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone https://github.com
   ```

2. **Configure User Secrets** in the API project (set your PostgreSQL connection string and JWT secret key):
   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=CoffeeDb;Username=postgres;Password=your_password"
   dotnet user-secrets set "Jwt:Key" "your_super_secret_key_at_least_32_characters_long"
   ```

3. **Apply database migrations:**
   ```bash
   dotnet ef database update
   ```

4. **Run the application:**
   Start the API project and open Swagger UI at `https://localhost:<port>/swagger`.

PetProjectCoffee (In Progress)

A backend Web API for a coffee shop application built with Clean Architecture principles. The project implements product catalog management, JWT authentication, automated database seeding, and automated testing.

🛠 Tech Stack

• Framework: .NET / ASP.NET Core Web API
• Database: PostgreSQL + Entity Framework Core
• Authentication: JWT (JSON Web Tokens) + PasswordHasher
• Architecture: Clean Architecture (Domain, Application, Infrastructure, WebAPI)
• Testing: xUnit, NSubstitute, EF Core In-Memory / SQLite In-Memory
• Containerization: Docker & Docker Compose
• API Documentation: Swagger / OpenAPI

✅ Implemented Features

• Authentication & Users:
	• User registration with secure password hashing.
	• User login with JWT token generation.
	• Endpoint protection using role-based and policy-based authorization ([Authorize]).
	• Automatic seeding of a default Administrator account on startup for quick API testing.
• Product Management:
	• Full CRUD operations (Create, Read, Update, Delete) for menu items.
	• Optimized database queries using EF Core projections and DTO mapping.
• Testing:
	• Unit and integration tests covering UserService and ProductService using SQLite In-Memory and EF Core In-Memory providers.
• Infrastructure & Security:
	• Database migrations and entity configurations via Fluent API, applied automatically on application startup.
	• Sensitive configuration data isolated using .NET User Secrets and environment variables.

🗺 Roadmap

• [ ] Shopping cart and order checkout flow (OrderService).
• [ ] User balance top-up and balance-based order payments.
• [ ] Cumulative loyalty discount system based on total spending.
• [ ] Email service for sending registration verification codes.
• [ ] Background service (IHostedService / BackgroundService) for automated birthday greeting emails.

🚀 Getting Started


Option 1: Run with Docker (Recommended)

1. Clone the repository:bash
git clone https://github.com/SvshNick-Mian/PetProjectCoffee
cd PetProjectCoffee
2. Start the application and PostgreSQL container:bash
docker-compose up --build
Database migrations and initial data seeding will run automatically upon startup.
3. Open Swagger UI:
Navigate to http://localhost:8080/swagger in your browser to explore and test the API.

Option 2: Run Locally (Without Docker)

1. Configure User Secrets in the API project (set your PostgreSQL connection string and JWT secret key):bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=CoffeeDb;Username=postgres;Password=your_password"
dotnet user-secrets set "Jwt:Key" "your_super_secret_key_at_least_32_characters_long"
2. Run the application:bash
dotnet run --project src/PetProjectCoffe
(Migrations will be applied automatically on startup if the database is accessible).

🔑 Default Admin Credentials

To immediately test protected endpoints in Swagger without registering a new user, log in via POST /api/auth/login using the pre-seeded administrator account:
• Email: admin@coffe.local
• Password: Admin123!

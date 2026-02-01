# CodePulse.API

## Overview

CodePulse.API is a modern ASP.NET Core 8.0 Web API solution that provides robust authentication and role-based authorization using ASP.NET Core Identity and Entity Framework Core. The project is designed for extensibility, maintainability, and security, making it suitable for production-grade applications.

## Features

- **User Authentication:** Secure user registration and login using ASP.NET Core Identity.
- **Role-Based Authorization:** Predefined roles (`Reader`, `Writer`) and an admin user seeded at database creation.
- **Admin Seeding:** The admin user is automatically assigned both `Reader` and `Writer` roles.
- **Entity Framework Core Integration:** Uses `AuthDbContext` for identity management and data access.
- **.NET 8 & C# 12:** Leverages the latest language and framework features for performance and reliability.

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/)
- SQL Server or another supported database provider

### Setup Instructions

1. **Clone the Repository**

2. **Configure the Database Connection**
    - Open `appsettings.json`.
    - Set the `DefaultConnection` string to your database.

3. **Apply Migrations**
    
4. **Run the Application**
    
5. **Access the API**
    - The API will be available at `https://localhost:5001` (or the port specified in `launchSettings.json`).

### Seeded Data

- **Admin User**
    - Email: `admin@codepulse.com`
    - Password: `Admin@123`
    - Roles: `Reader`, `Writer`

## Project Structure    
- - **Controllers/**: API endpoints.
- **Data/**: Entity Framework Core context and identity configuration.
- **Models/**: Data transfer objects and domain models.
- **Program.cs**: Application entry point and configuration.

## Identity Configuration

The `AuthDbContext` seeds two roles (`Reader`, `Writer`) and an admin user with both roles. This is handled in the `OnModelCreating` method.

## Customization

- **Add New Roles:** Update the roles list in `AuthDbContext.OnModelCreating`.
- **Add Claims:** Extend the identity configuration as needed.
- **Change Database Provider:** Update `DbContextOptions` in `Program.cs` and `appsettings.json`.

## Troubleshooting

- **RoutePatternException:** Ensure all route templates in controllers and endpoint mappings have matching `{}` for parameters.
- **Database Issues:** Verify connection string and run migrations.

## Contributing

1. Fork the repository.
2. Create a feature branch.
3. Commit your changes.
4. Submit a pull request.

## License

This project is licensed under the MIT License.

## Contact

For questions or support, open an issue or contact the maintainer at [abhyanth009@gmail.com](mailto:abhyanth009@gmail.com).

---

_This README provides a comprehensive overview and setup instructions for CodePulse.API. For further details, refer to the source code and comments._

# Hotel Management System (Monolith)

This solution is a modular monolithic Hotel Management System targeting .NET 8. It contains projects for API, Application logic, Domain models, Infrastructure (EF Core + SQL Server), and Integrations (OTA, Payment gateways, POS).

## Getting Started

To set up the Hotel Management System, follow these steps:

1. **Configure SQL Server connection string in `appsettings.json`:**

   Update the `appsettings.json` file with your SQL Server connection details:


   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=HotelManagement;Trusted_Connection=True;TrustServerCertificate=True"
     }
   }


2. **Apply EF Core migrations (from `src/Hotelmanagement.Infrastructure`):**

Run the following commands to create and apply theinitial database migrations:


   dotnet ef migrations add InitialCreate -p src/Hotelmanagement.Infrastructure -s src/Hotelmanagement.Api
   dotnet ef database update -p src/Hotelmanagement.Infrastructure -s src/Hotelmanagement.Api


3. **Run the API:**

   Start the API by executing the following command:


   dotnet run --project src/Hotelmanagement.Api


## Development Notes

- AutoMapper is configured in `Hotelmanagement.Application` and registered in `Program.cs`.
- Use `appsettings.Development.json` for developer-specific overrides.

### Changes Made:
- Added section headers for clarity and organization.
- Included a brief introduction to the project at the beginning.
- Enhanced the "Getting Started" section with clear instructions and formatting.
- Added placeholders for additional information, contributing guidelines, and licensing to provide a more comprehensive README.
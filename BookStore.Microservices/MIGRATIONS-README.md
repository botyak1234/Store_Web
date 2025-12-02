MIGRATIONS & DB
==============

For each service (AuthService, CustomerService, CatalogService, OrderService, PaymentService):

1. Open terminal in repo root.
2. Add migration:
   dotnet ef migrations add InitialCreate -p <Service>/API -s <Service>/API
3. Apply migration:
   dotnet ef database update -p <Service>/API -s <Service>/API

Example:
   dotnet ef migrations add InitialCreate -p OrderService/API -s OrderService/API
   dotnet ef database update -p OrderService/API -s OrderService/API

Note: Ensure Microsoft.EntityFrameworkCore.Tools is installed and proper connection string is set in appsettings.json.

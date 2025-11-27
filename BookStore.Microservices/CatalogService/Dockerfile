FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY CatalogService/API/CatalogService.API.csproj CatalogService/API/
COPY CatalogService/Application/CatalogService.Application.csproj CatalogService/Application/
COPY CatalogService/Domain/CatalogService.Domain.csproj CatalogService/Domain/
COPY CatalogService/Infrastructure/CatalogService.Infrastructure.csproj CatalogService/Infrastructure/

RUN dotnet restore CatalogService/API/CatalogService.API.csproj

COPY . .
RUN dotnet publish CatalogService/API/CatalogService.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8082
ENTRYPOINT ["dotnet", "CatalogService.API.dll"]

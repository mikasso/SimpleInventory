# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Copy solution and project files
COPY ["SimpleInventory.sln", "./"]
COPY ["Inventory.API/Inventory.API.csproj", "Inventory.API/"]
COPY ["Inventory.Infrastructure/Inventory.Infrastructure.csproj", "Inventory.Infrastructure/"]
COPY ["Inventory.Domain/Inventory.Domain.csproj", "Inventory.Domain/"]

# Restore dependencies
RUN dotnet restore

# Copy source code
COPY ["Inventory.API/", "Inventory.API/"]
COPY ["Inventory.Infrastructure/", "Inventory.Infrastructure/"]
COPY ["Inventory.Domain/", "Inventory.Domain/"]

# Build
RUN dotnet build -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 8080
EXPOSE 8443

ENTRYPOINT ["dotnet", "Inventory.API.dll"]

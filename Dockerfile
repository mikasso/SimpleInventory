FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Directory.Packages.props", "."]
COPY ["SimpleInventory.slnx", "."]
COPY ["Inventory.API/Inventory.API.csproj", "Inventory.API/"]
COPY ["Inventory.Infrastructure/Inventory.Infrastructure.csproj", "Inventory.Infrastructure/"]
COPY ["Inventory.Domain/Inventory.Domain.csproj", "Inventory.Domain/"]
RUN dotnet restore "Inventory.API/Inventory.API.csproj"

COPY . .
RUN dotnet build "Inventory.API/Inventory.API.csproj" -c Release --no-restore -o /app/build

FROM build AS publish
RUN dotnet publish "Inventory.API/Inventory.API.csproj" -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080 8443
USER $APP_UID
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Inventory.API.dll"]

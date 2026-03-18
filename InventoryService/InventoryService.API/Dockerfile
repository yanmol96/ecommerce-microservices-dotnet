# -------- BUILD STAGE --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore InventoryService/InventoryService.API/InventoryService.API.csproj
RUN dotnet publish InventoryService/InventoryService.API/InventoryService.API.csproj -c Release -o /app

# -------- RUNTIME STAGE --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app .

ENTRYPOINT ["dotnet", "InventoryService.API.dll"]
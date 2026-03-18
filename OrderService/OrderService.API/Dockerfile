# -------- BUILD STAGE --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore OrderService/OrderService.API/OrderService.API.csproj
RUN dotnet publish OrderService/OrderService.API/OrderService.API.csproj -c Release -o /app

# -------- RUNTIME STAGE --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app .

ENTRYPOINT ["dotnet", "OrderService.API.dll"]
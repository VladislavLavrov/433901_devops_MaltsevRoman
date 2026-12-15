
# Этап 1. Сборка приложения
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src

COPY ["ChargeOptimization.csproj", "./"]

RUN dotnet restore "ChargeOptimization.csproj"

COPY . .

RUN dotnet publish "ChargeOptimization.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Этап 2. Запуск приложения
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "ChargeOptimization.dll"]

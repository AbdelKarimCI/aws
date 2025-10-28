# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ./src/Facturation.Domain/Facturation.Domain.csproj src/Facturation.Domain/
COPY ./src/Facturation.Data/Facturation.Data.csproj src/Facturation.Data/
COPY ./src/Facturation.Infrastructure/Facturation.Infrastructure.csproj src/Facturation.Infrastructure/
COPY ./src/Facturation.Worker/Facturation.Worker.csproj src/Facturation.Worker/
RUN dotnet restore src/Facturation.Worker/Facturation.Worker.csproj
COPY ./src/ ./src/
RUN dotnet publish src/Facturation.Worker/Facturation.Worker.csproj -c Release -o /app/publish --no-restore

# Stage 2: runtime
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Facturation.Worker.dll"]

# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ./src/Facturation.Domain/Facturation.Domain.csproj src/Facturation.Domain/
COPY ./src/Facturation.Data/Facturation.Data.csproj src/Facturation.Data/
COPY ./src/Facturation.Infrastructure/Facturation.Infrastructure.csproj src/Facturation.Infrastructure/
COPY ./src/Facturation.Api/Facturation.Api.csproj src/Facturation.Api/
RUN dotnet restore src/Facturation.Api/Facturation.Api.csproj
COPY ./src/ ./src/
RUN dotnet publish src/Facturation.Api/Facturation.Api.csproj -c Release -o /app/publish --no-restore

# Stage 2: runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "Facturation.Api.dll"]

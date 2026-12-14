
# BUILD STAGE
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build

WORKDIR /src

# Copy project files
COPY . .

# Publish application
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# RUNTIME STAGE
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final

WORKDIR /app

# Copy published application from build stage
COPY --from=build /app/publish .

# Application port
EXPOSE 8080

# Start application
ENTRYPOINT ["dotnet", "PokemonReviewAPI.dll"]

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY PokemonReviewAPI/PokemonReviewAPI.csproj PokemonReviewAPI/
RUN dotnet restore PokemonReviewAPI/PokemonReviewAPI.csproj
COPY PokemonReviewAPI/ PokemonReviewAPI/
RUN dotnet publish PokemonReviewAPI/PokemonReviewAPI.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
RUN useradd -m appuser && chown -R appuser /app
USER appuser
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PokemonReviewAPI.dll"]

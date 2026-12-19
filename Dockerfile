# Obraz produkcyjny aplikacji CoGdziePłock (budowanie wieloetapowe)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY CoGdziePlock.sln ./
COPY src/CoGdziePlock.Web/CoGdziePlock.Web.csproj src/CoGdziePlock.Web/
COPY tests/CoGdziePlock.Tests/CoGdziePlock.Tests.csproj tests/CoGdziePlock.Tests/
RUN dotnet restore
COPY . .
RUN dotnet publish src/CoGdziePlock.Web/CoGdziePlock.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
# Łańcuch połączenia przekazujemy zmienną środowiskową:
#   -e ConnectionStrings__DefaultConnection="Server=...;Database=CoGdziePlock;..."
ENTRYPOINT ["dotnet", "CoGdziePlock.Web.dll"]

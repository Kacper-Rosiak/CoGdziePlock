# CoGdziePłock

Aplikacja internetowa do ogłaszania i wyszukiwania wydarzeń w Płocku – koncertów, meczów,
warsztatów, wydarzeń dla dzieci i studentów.

Projekt zaliczeniowy z przedmiotu **Programowanie aplikacji internetowych**
(Szkoła Wyższa im. Pawła Włodkowica w Płocku). Interfejs powstał na podstawie wcześniejszego
projektu UX/UI „CoGdziePłock” (Figma).

**Autorzy:** Kacper Rosiak (58852), Damian Wałęsa (58453)

## Technologie

- ASP.NET Core 8 MVC, widoki Razor
- Entity Framework Core 8 + SQL Server (LocalDB)
- ASP.NET Core Identity
- Bootstrap 5, Bootstrap Icons

## Uruchomienie

1. Otwórz `CoGdziePlock.sln` w Visual Studio 2022 (wymagany .NET 8 SDK).
2. W konsoli menedżera pakietów: `Add-Migration InitialCreate`, a następnie `Update-Database`.
3. Uruchom projekt (F5). Przy pierwszym starcie klasa `AppSeeder` doda przykładowe dane.

Prace w toku – kolejne funkcje będą dodawane w osobnych gałęziach.

# CoGdziePłock

Aplikacja internetowa do ogłaszania i wyszukiwania wydarzeń w Płocku – koncertów, meczów,
warsztatów, wydarzeń dla dzieci i studentów. Mieszkańcy i organizatorzy zgłaszają wydarzenia,
a administrator je moderuje przed publikacją.

Projekt zaliczeniowy z przedmiotu **Programowanie aplikacji internetowych**
(Szkoła Wyższa im. Pawła Włodkowica w Płocku, kierunek Informatyka).
Interfejs powstał na podstawie wcześniejszego projektu UX/UI „CoGdziePłock” (Figma).

**Autorzy:** Kacper Rosiak (58852), Damian Wałęsa (58453)

![CI](https://github.com/OWNER/CoGdziePlock/actions/workflows/ci.yml/badge.svg)

## Funkcje

| Rola | Możliwości |
|------|-----------|
| Gość | przeglądanie wydarzeń, karuzela wyróżnionych, wyszukiwarka i filtry (kategoria, data, wstęp), kalendarz miesięczny, szczegóły wydarzenia, eksport do kalendarza (.ics), udostępnianie linku |
| Użytkownik zalogowany | rejestracja i logowanie, formularz „Zgłoś wydarzenie” z plakatem, panel „Moje zgłoszenia” ze statusami, edycja i usuwanie własnych zgłoszeń |
| Administrator | pulpit z KPI, kolejka moderacji (akceptacja / odrzucenie z powodem), poprawianie treści, wyróżnianie wydarzeń, zarządzanie użytkownikami (blokada, rola) i kategoriami |

Dostępność (WCAG 2.1 AA, Zarządzenie Rektora SWPW nr 14/2021): tryb wysokiego kontrastu, zmiana rozmiaru
tekstu, link „Przejdź do treści”, pełna obsługa klawiaturą, deklaracja dostępności.

## Technologie

- **ASP.NET Core 8 MVC** (C# 12), widoki Razor i widoki częściowe
- **Entity Framework Core 8** + **SQL Server** (LocalDB w środowisku deweloperskim)
- **ASP.NET Core Identity** – konta, role, hashowanie haseł, blokada po nieudanych logowaniach
- **Bootstrap 5**, **Bootstrap Icons**, jQuery Validation (walidacja po stronie klienta)
- kroje **Inter** i **Plus Jakarta Sans** (licencja SIL OFL, pliki lokalne w `wwwroot/lib/fonts`)
- **xUnit** + EF Core InMemory – testy jednostkowe
- **GitHub Actions** – ciągła integracja

## Uruchomienie (Visual Studio 2022)

1. Zainstaluj Visual Studio 2022 (17.8+) z obciążeniem **ASP.NET i tworzenie aplikacji internetowych**
   (zawiera SQL Server Express LocalDB) oraz .NET 8 SDK.
2. Otwórz `CoGdziePlock.sln`.
3. **Narzędzia → Menedżer pakietów NuGet → Konsola menedżera pakietów**, projekt domyślny `CoGdziePlock.Web`:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```
4. Uruchom aplikację (**F5**). Przy starcie zostaną utworzone role, konta testowe i przykładowe wydarzenia.

Wiersz poleceń (Windows/Linux/macOS):

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate --project src/CoGdziePlock.Web
dotnet ef database update --project src/CoGdziePlock.Web
dotnet run --project src/CoGdziePlock.Web
```

> Jeśli uruchomisz aplikację przed dodaniem migracji, baza zostanie utworzona bezpośrednio z modelu
> (`EnsureCreated`). Aby potem przejść na migracje, usuń bazę (`Drop-Database`) i wykonaj krok 3.

Łańcuch połączenia znajduje się w `src/CoGdziePlock.Web/appsettings.json` (`ConnectionStrings:DefaultConnection`).

### Konta testowe

| Rola | E-mail | Hasło |
|------|--------|-------|
| Administrator | admin@cogdzieplock.pl | `Admin123!` |
| Użytkownik | jan.kowalski@example.com | `Uzytkownik1!` |
| Użytkownik | anna.nowak@example.com | `Uzytkownik1!` |

Role w aplikacji: `admin` i `user`. Konta i przykładowe dane tworzy klasa `Data/AppSeeder.cs`
(metoda `Initialize`) – przed wdrożeniem produkcyjnym zmień tam hasło administratora.

### Najważniejsze adresy

| Adres | Strona |
|-------|--------|
| `/Events?Fraza=koncert&Kategoria=3` | lista wydarzeń z wyszukiwaniem i filtrem kategorii |
| `/Events/Details/5`, `/Events/Calendar` | szczegóły wydarzenia, kalendarz |
| `/Events/Create`, `/Events/MyEvents` | zgłoszenie wydarzenia, moje zgłoszenia (po zalogowaniu) |
| `/Account/Login`, `/Account/Register` | logowanie, rejestracja |
| `/Admin`, `/Moderation`, `/Users`, `/Categories` | panel administratora (rola `admin`) |

## Testy

```bash
dotnet test
```

## Struktura repozytorium

```
CoGdziePlock.sln
src/CoGdziePlock.Web/          aplikacja ASP.NET Core MVC
  Controllers/                 Home, Events, Account oraz panel administratora:
                               Admin, Moderation, Users, Categories
  Data/                        ApplicationDbContext, AppSeeder (dane startowe)
  Infrastructure/              ImageFileUpload (zapis plakatów), polskie komunikaty Identity
  Models/                      encje (Event, Category, AppUser) i modele widoków
  Views/                       widoki Razor
  wwwroot/                     CSS, JS, grafiki, posters/ (plakaty)
tools/plakaty.py               generator przykładowych plakatów SVG (python tools/plakaty.py)
tests/CoGdziePlock.Tests/      testy jednostkowe xUnit
docs/                          dokumentacja projektu i diagramy
.github/                       workflow CI, szablony zgłoszeń i PR
```

## Praca z repozytorium

- Gałęzie: `main` (chroniona, tylko przez pull request), `feat/…`, `fix/…`, `docs/…`, `test/…`, `chore/…`.
- Commity: jeden commit = jedna logiczna zmiana, opis w 3. osobie czasu teraźniejszego
  („Dodaje…”, „Poprawia…”), w stopce `Refs #nr` lub `Closes #nr`.
- Wersjonowanie semantyczne `MAJOR.MINOR.PATCH` – zob. [CHANGELOG.md](CHANGELOG.md).

## Licencja

[MIT](LICENSE)

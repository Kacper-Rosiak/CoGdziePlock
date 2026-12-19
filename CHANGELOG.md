# Historia zmian

Format pliku: [Keep a Changelog](https://keepachangelog.com/pl/1.1.0/),
numeracja wersji: [Semantic Versioning](https://semver.org/lang/pl/).

## [1.0.0] – 2026-12-18

### Dodano
- Szkielet aplikacji ASP.NET Core 8 MVC, model danych (wydarzenia, kategorie, użytkownicy),
  baza SQL Server przez Entity Framework Core i dane startowe (`AppSeeder`).
- Strona główna z karuzelą wyróżnionych i listą najbliższych wydarzeń, strony informacyjne,
  deklaracja dostępności i mapa strony.
- Lista wydarzeń z wyszukiwarką, filtrami i stronicowaniem, szczegóły wydarzenia,
  kalendarz miesięczny i eksport do kalendarza (.ics).
- Rejestracja i logowanie (ASP.NET Core Identity) z polskimi komunikatami.
- Zgłaszanie wydarzeń z plakatem, panel „Moje zgłoszenia”, edycja i usuwanie własnych zgłoszeń.
- Panel administratora: pulpit ze wskaźnikami, moderacja zgłoszeń, zarządzanie użytkownikami i kategoriami.
- Funkcje dostępności: wysoki kontrast, zmiana rozmiaru tekstu, link „Przejdź do treści”.
- Testy jednostkowe (xUnit), ciągła integracja (GitHub Actions) i dokumentacja projektu.

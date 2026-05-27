# GameReportSystem

Program konsolowy w C# pokazujacy system generowania i zapisywania raportow gracza.

Projekt zawiera wymagane wzorce:

- Strategy - osobne strategie raportow: tekst, JSON i CSV.
- Factory - `ReportStrategyFactory` wybiera strategie po `ReportType`.
- Dependency Injection - `ReportService` dostaje strategie i zapis przez konstruktor.
- Adapter - `FileSaverAdapter` dopasowuje `ExternalFileSaver` do `IReportSaver`.
- Fasada - `ReportFacade` upraszcza uzycie systemu w `Program.cs`.

Uruchomienie:

```bash
dotnet run
```

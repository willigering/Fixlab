# FixLab – Die interaktive Fehlerwerkstatt

Windows-App der Gering Digital DEV Suite: simulierte Hardware- und Netzwerkstörungen finden und beheben.

- 9 Tickets mit zufällig gewählter Ursache
- Arbeitsplatz mit Teilen zum Prüfen und Reparieren
- Nachgebildete Eingabeaufforderung (`ipconfig`, `ping`, `tracert`, `nslookup`, …)
- Bewertung mit Sternen, gestufte Hinweise, Dokumentation der Ursache

Alles ist Simulation. Am echten Rechner wird nichts verändert.

Download und Updates laufen über die [DEV Suite](https://github.com/willigering/LabSuite).

## Bauen

    dotnet test tests/FixLab.Tests/FixLab.Tests.csproj
    dotnet build src/FixLab/FixLab.csproj -c Release

Lizenz: MIT

# Notatnik (Zadanie 3.2)

Aplikacja desktopowa w Avalonia UI zapisująca notatki do pliku `notatki.md` w kodowaniu UTF-8 (najnowsza notatka na górze, pełna obsługa polskich znaków, bezpieczne parsowanie wielu wpisów oraz obsługa błędów zapisu przez `try`/`catch`).

## Porównanie rundy 2 i jej powtórki (`runda-2-powtorka.md`)

W `runda-2-powtorka.md` zamiast długiej pauzy (`—`) między datą a tytułem pojawił się zwykły łącznik (`-`), mimo że treść prośby była identyczna jak w rundzie 2. Zjawisko niedeterminizmu mogło odpowiadać za drobne różnice w detalach formatowania między rundami 1–4 (np. wybór separatora czy białych znaków), jednak główne zmiany jakościowe wynikały z dopisania formatu oraz podania przykładów (few-shot).

## Rada z dokumentacji producenta modelu

- **Źródło:** [Prompting strategies — Gemini API Docs](https://ai.google.dev/gemini-api/docs/prompting-strategies) (odczytano: 2026-12-08)
- **Rada:** Jasne oddzielanie instrukcji od danych i przykładów za pomocą wyraźnych ograniczników (np. znaczników lub bloków kodu), zamiast mieszania ich w jednym akapicie.
- **Wpływ na notatnik:** Wyraźne oddzielenie przykładów formatu od reszty polecenia sprawiło, że parser i zapis w `notatki.md` od razu trzymały się dokładnie wskazanej struktury bez dopisywania zbędnych nagłówków czy separatorów.

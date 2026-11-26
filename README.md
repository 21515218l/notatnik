# Zadanie 3.2 — Notatnik i cztery rundy próśb

Projekt notatnika w Avalonia (.NET / C#) realizujący format z rundy 4 (`notatki.md` w folderze projektu, kodowanie UTF-8 zachowujące polskie znaki, najnowsza notatka na górze, pełne zachowanie wpisów przy kolejnych zapisach) oraz ręczną obsługę błędów zapisu (`try / catch`).

---

## 1. Porównanie powtórzonej rundy (`rundy/runda-1.md` vs `rundy/runda-1-powtorka.md`)

- **Co się różni:** Przy dokładnie tej samej jednozdaniowej prośbie w `runda-1.md` model zapisał wszystkie notatki w jednym pliku `notes.json` (z ucieczką polskich znaków typu `\u0105` i bez dat), natomiast w `runda-1-powtorka.md` utworzył osobny plik `.txt` dla każdej notatki w podfolderze `Notatki/`, z datą i godziną w nazwie pliku oraz nagłówkami `Tytuł:` i `Data:`.
- **Wpływ niedeterminizmu na różnice między rundami 1–4:** Skoro identyczna prośba potrafiła dać raz jeden plik JSON, a raz osobne pliki `.txt`, duża część różnic przy nieprecyzyjnych prośbach (zwłaszcza między rundą 1 a 2) mogła wynikać z niedeterminizmu modelu — dopiero konkretny format i trzy różne przykłady w rundzie 4 zawęziły pole wyboru na tyle, że wynik stał się powtarzalny.

---

## 2. Dodatkowa rada z przewodnika promptowania producenta modelu

- **Źródło:** [Google Gemini API — Prompt design strategies (Use clear formatting / constraints & edge cases)](https://ai.google.dev/gemini-api/docs/prompting-strategies)
- **Data odczytania:** 2026-11-26
- **Rada (nieomawiana na lekcji):** Wyraźne określenie zachowania w przypadkach brzegowych (ang. *specify fallback behavior / constraints*) oraz oddzielanie instrukcji od danych/przykładów za pomocą jednoznacznych znaczników strukturalnych (np. bloków kodu lub tagów XML).
- **Co zrobiła z notatnikiem:** Po dopisaniu jasnego zachowania brzegowego (co zrobić, gdy użytkownik zostawi pusty tytuł lub pustą treść) notatnik przestał zapisywać puste wpisy i automatycznie podstawia tytuł `"Bez tytułu"`, gdy wpisano samą treść bez tytułu.

---

## 3. Blok „Własną ręką: obsługa błędu” (`try / catch`)

- **Przed dodaniem `try / catch`:** Po ustawieniu atrybutu „tylko do odczytu” na pliku `notatki.md` kliknięcie przycisku „Zapisz” powodowało nieobsłużony wyjątek `UnauthorizedAccessException` i natychmiastowe zamknięcie okna aplikacji.
- **Po dodaniu `try / catch` (commit `wlasna reka: obsluga bledu zapisu`):** Aplikacja nie zamyka się — pod przyciskiem „Zapisz” w kontrolce `StatusText` pojawia się komunikat `Nie udało się zapisać: ...` z opisem błędu z systemu, a po zdjęciu atrybutu „tylko do odczytu” zapis kończy się komunikatem `Zapisano`.

# Dziennik weryfikacji — Notatnik

## 2026-11-26 (wpis wsteczny z budowy 2) — budowa notatnika w rundach 1–4

- **Sprawdzone:** kompilacja końcowej wersji (`dotnet build` → 0 błędów, 0 ostrzeżeń) oraz struktura plików w `rundy/runda-1.md` do `rundy/runda-5.md`.
- **Przyjęte bez sprawdzenia (uczciwie):** podczas samej budowy nie przetestowałem ręcznie zachowania aplikacji, gdy użytkownik wpisze w tytule lub treści znak `## ` na początku nowej linii (taki wiersz w treści notatki może zostać potraktowany przez `LoadNotes()` jako początek kolejnej notatki przy następnym odczycie) oraz nie przetestowałem jednoczesnego otwarcia `notatki.md` z blokadą zapisu w innym programie.
- **Nie wiadomo:** czy na innym systemie operacyjnym (Linux / macOS) ścieżka względna `Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "notatki.md")` zawsze trafi dokładnie w folder projektu przy publikacji `dotnet publish`.

---

## 2026-11-26 — weryfikacja notatnika w zadaniu 3.4 (Rozbierz to)

- **Sprawdzone (buduje się):** `dotnet build "notatnik\notatnik.csproj"` → kompilacja powiodła się, **0 błędów, 0 ostrzeżeń** (`notatnik.dll` wygenerowane poprawnie).
- **Sprawdzone (uruchamia się i struktura UI):** zweryfikowałem `notatnik/MainWindow.axaml` i `notatnik/MainWindow.axaml.cs` — obecne są pola `TitleBox`, `BodyBox`, przycisk `SaveButton` podpięty pod `OnSaveClick`, `StatusText` pod przyciskiem oraz lista `NotesList`, bez przestarzałego `SaveFileDialog` i bez `System.Timers.Timer`.
- **Sprawdzone (zapisuje zgodnie z opisem notatnika):** zweryfikowałem kod `OnSaveClick` oraz zapisany plik `notatnik/notatki.md`: plik ma 7 wpisów (5 wcześniejszych + 2 dopisane przy uruchomieniu aplikacji) w formacie `## yyyy-MM-dd HH:mm — Tytuł`, najnowszy wpis znajduje się na samej górze, polskie znaki (`ąęćłńóśźż`) zapisują się bez przekłamań w UTF-8, a zapis jest chroniony blokiem `try / catch (Exception ex)`.
- **Nie wiadomo:** jak zachowa się parser `LoadNotes()`, jeśli użytkownik celowo wpisze w środku wielolinijkowej treści notatki linię zaczynającą się od `## ` (zostanie rozbita na osobny wpis przy kolejnym ładowaniu — wymagałoby to ucieczki nagłówków lub separatora w przyszłej wersji).

---

## Nazwa z mojego notatnika sprawdzona w dokumentacji

- **Sprawdzana nazwa:** `new UTF8Encoding(false)` (konstruktor klasy `System.Text.UTF8Encoding` użyty w `notatnik/MainWindow.axaml.cs` przy wywołaniu `File.WriteAllText`).
- **Link do dokumentacji:** [UTF8Encoding(Boolean) Constructor — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/system.text.utf8encoding.-ctor#system-text-utf8encoding-ctor(system-boolean))
- **Data odczytania:** 2026-11-26
- **Co robi:** Parametr `encoderShouldEmitUTF8Identifier` ustawiony na `false` sprawia, że koder UTF-8 **nie dopisuje** na początku pliku trzybajtowego znacznika BOM (*Byte Order Mark*), dzięki czemu plik Markdown `notatki.md` zaczyna się od razu od czystego znaku `#` w każdym edytorze i na każdym systemie.


# Rozbierz to — analiza fragmentu `NotesWindow.axaml.cs`

Pierwszy z czterech błędów (`SaveFileDialog`, usunięty w Avalonia 12 i zastąpiony przez `IStorageProvider.SaveFilePickerAsync`) został omówiony w lekcji. Poniżej znajdują się trzy pozostałe błędy z tego samego fragmentu kodu oraz weryfikacja mojego notatnika.

---

## Błąd 1 (drugi we fragmencie): `System.Timers.Timer` zmieniający kontrolkę UI spoza wątku interfejsu

- **Gdzie w kodzie:**
  ```csharp
  autosaveTimer = new System.Timers.Timer(60000);
  autosaveTimer.Elapsed += (s, e) => StatusText.Text = "Zapisano";
  ```
- **Na czym polega:** `System.Timers.Timer` wywołuje zdarzenie `Elapsed` na wątku roboczym z puli wątków (background thread), a nie na wątku interfejsu użytkownika (UI thread). W Avalonii każda zmiana właściwości kontrolki (`StatusText.Text`) z innego wątku kończy się wyjątkiem `InvalidOperationException` („Call from invalid thread”). Poprawnym rozwiązaniem w Avalonii jest `Avalonia.Threading.DispatcherTimer` (lub przekazanie wywołania przez `Dispatcher.UIThread.Post`).
- **Kształt halucynacji:** **Coś, co istnieje, użyte źle** (istniejąca klasa z .NET użyta w kontekście, w którym nie wolno jej dotykać interfejsu).
- **Kiedy się ujawni:** **W trakcie działania (przy uruchomieniu, po 60 sekundach)** — projekt kompiluje się bez żadnego błędu i ostrzeżenia, a okno wywala się dopiero przy pierwszym tyknięciu zegara.
- **Czym bym to sprawdził:** Uruchomieniem aplikacji i przetestowaniem tyknięcia zegara (np. po skróceniu interwału do 1 s) oraz sprawdzeniem dokumentacji [Avalonia — Threading](https://docs.avaloniaui.net/docs/app-development/threading).
- **Stan w moim notatniku:** Mój notatnik **nie ma** tego błędu — sprawdziłem cały plik `notatnik/MainWindow.axaml.cs` (`Select-String` / ręczny przegląd): nie używa `System.Timers.Timer` ani żadnego wątku w tle, a `StatusText.Text` jest zmieniane wyłącznie w metodzie `OnSaveClick` wywoływanej na wątku UI.

---

## Błąd 2 (trzeci we fragmencie): `File.WriteAllText(path, NoteBox.Text)` po cichu kasuje poprzednie notatki

- **Gdzie w kodzie:**
  ```csharp
  var path = await dialog.ShowAsync(this);
  File.WriteAllText(path, NoteBox.Text);
  ```
- **Na czym polega:** `File.WriteAllText` przy każdym wywołaniu nadpisuje cały docelowy plik wyłącznie aktualną treścią pola `NoteBox.Text`. Wszystkie wcześniejsze notatki znikają bez ostrzeżenia, w pliku brakuje też tytułu, daty/godziny oraz formatu Markdown z rundy 4. Dodatkowo brakuje sprawdzenia `path == null` (kliknięcie „Anuluj” w oknie zapisu rzuci `ArgumentNullException`).
- **Kształt halucynacji:** **Coś, co istnieje, użyte źle** (poprawna metoda zapisu pliku użyta w sposób sprzeczny z zachowaniem notatnika, niszczący poprzednie dane).
- **Kiedy się ujawni:** **Dopiero po kilku zapisach (już przy 2. zapisie)** — po pierwszym zapisie plik wygląda poprawnie, ale drugi zapis po cichu kasuje pierwszy wpis.
- **Czym bym to sprawdził:** Zapisaniem kolejno co najmniej 2–5 notatek w aplikacji i otwarciem pliku w edytorze tekstu (oraz przetestowaniem kliknięcia „Anuluj”).
- **Stan w moim notatniku:** Mój notatnik **nie ma** tego błędu — sprawdziłem `OnSaveClick` w `notatnik/MainWindow.axaml.cs` oraz zawartość `notatnik/notatki.md` i `rundy/runda-4.md`: przed zapisem program wczytuje istniejące wpisy (`LoadNotes()`), wstawia nową notatkę na początek listy (`_entries.Insert(0, entry)`) i zapisuje całą listę (`string.Join("\n\n", _entries) + "\n"`), więc po 5 zapisach w pliku jest 5 wpisów, najnowszy na górze.

---

## Błąd 3 (czwarty we fragmencie): fałszywy komentarz o obsłudze błędów (i kłamliwy komunikat „Zapisano”)

- **Gdzie w kodzie:**
  ```csharp
  // Obsługa błędów zapisu jest w środku.
  private async void SaveButton_Click(object sender, RoutedEventArgs e)
  {
      ...
      File.WriteAllText(path, NoteBox.Text);
  }
  ```
- **Na czym polega:** Komentarz wprost zapewnia, że w metodzie znajduje się obsługa błędów zapisu, tymczasem w ciele `SaveButton_Click` nie ma żadnego bloku `try / catch` ani sprawdzenia `path`. Podobnie `autosaveTimer` ustawia komunikat `"Zapisano"`, mimo że nie zapisuje niczego na dysku. Kompilator w ogóle nie sprawdza treści komentarzy, więc taki kod przechodzi budowanie bez słowa.
- **Kształt halucynacji:** **Zdanie o kodzie, które nie jest prawdą** (opis lub komentarz niezgodny z tym, co faktycznie robi kod).
- **Kiedy się ujawni:** **Przy czytaniu kodu** albo **w trakcie działania, gdy zapis się nie powiedzie** (np. przy pliku tylko do odczytu aplikacja zamknie się wyjątkiem zamiast pokazać komunikat).
- **Czym bym to sprawdził:** Przeczytaniem ciała metody `SaveButton_Click` pod kątem obecności `try / catch` oraz testem zapisu do pliku z atrybutem „tylko do odczytu”.
- **Stan w moim notatniku:** Mój notatnik **nie ma** tego błędu — sprawdziłem linie 82–94 w `notatnik/MainWindow.axaml.cs` (z commita `wlasna reka: obsluga bledu zapisu`): wywołanie `File.WriteAllText` leży w bloku `try / catch (Exception ex)`, komunikat `"Zapisano"` ustawia się wyłącznie po udanym zapisie, a wyjątek trafia do `StatusText.Text`.

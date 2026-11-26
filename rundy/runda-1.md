# Runda 1 — wynik na dysku (`notes.json`)

Prośba (zero-shot, bez formatu):
> Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista zapisanych notatek. Notatki mają być zapisywane do pliku.

Plik powstały na dysku (`notes.json` w katalogu wyjściowym `bin/`):
```json
["Zakupy: mleko\nchleb","W\u0105tek z \u0105\u0107\u0119: kr\u00f3tka notatka testowa"]
```

Obserwacja: model sam wybrał format JSON bez wcięć, zapisał polskie znaki jako sekwencje `\u0105`, nie dodał daty ani godziny, a najnowsza notatka trafiła na koniec zamiast na górę.

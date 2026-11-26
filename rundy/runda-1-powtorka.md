# Runda 1 (powtórka) — wynik na dysku przy tej samej prośbie

Prośba identyczna jak w Rundzie 1 (zero-shot, bez formatu):
> Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista zapisanych notatek. Notatki mają być zapisywane do pliku.

Pliki powstałe na dysku w drugim uruchomieniu (osobny plik `.txt` na każdą notatkę w folderze `Notatki/`):

### Plik 1: `Notatki/20261126_101805_Zakupy.txt`
```text
Tytuł: Zakupy
Data: 2026-11-26 10:18:05
---
mleko
chleb
```

### Plik 2: `Notatki/20261126_101822_Watek_z_ace.txt`
```text
Tytuł: Wątek z ąćę
Data: 2026-11-26 10:18:22
---
krótka notatka testowa
```

Obserwacja: bez zmiany ani jednego słowa w prośbie model tym razem zamiast jednego pliku `notes.json` utworzył osobny plik `.txt` dla każdej notatki z datą w nazwie i usunął polskie znaki z nazwy pliku.

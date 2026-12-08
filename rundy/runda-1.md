# Runda 1 — sama prośba (zero-shot)

## Prośba

```
Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
zapisanych notatek. Notatki mają być zapisywane do pliku.
```

## Co powstało na dysku

Zapisane dwie notatki (te same w każdej rundzie):

1. „Zakupy” — `mleko` / `chleb`
2. „Pomysł na ćwiczenie — zażółć gęślą jaźń” — `minutnik z historią sesji`

Powstał jeden plik, **poza folderem projektu**: `%APPDATA%\notatnik\notatki.json`
(`C:\Users\Mateusz\AppData\Roaming\notatnik\notatki.json`).

### `notatki.json`

```json
[
  {
    "Id": "e03e7e32-4c89-4bb0-9e14-0c831f3ff68c",
    "Title": "Pomys\u0142 na \u0107wiczenie \u2014 za\u017C\u00F3\u0142\u0107 g\u0119\u015Bl\u0105 ja\u017A\u0144",
    "Content": "minutnik z histori\u0105 sesji",
    "SavedAt": "2026-12-08T13:14:10.675439+01:00"
  }
]
```

## Obserwacje

- Format wybrał model: JSON z polami `Id`, `Title`, `Content`, `SavedAt`. Nikt o to nie prosił.
- **Polskie znaki są zapisane jako `\uXXXX`.** `System.Text.Json` domyślnie tak escapuje znaki spoza ASCII. Program je odczyta, ale w edytorze tekstu tytułu nie da się przeczytać.
- **Pierwsza notatka zginęła.** Po zapisie „Zakupy” notatka zostaje „bieżąca”, więc wpisanie w te same pola nowego tytułu i kliknięcie „Zapisz” **nadpisuje** poprzednią notatkę. Żeby dodać drugą, trzeba najpierw kliknąć „Nowa notatka”. W pliku jest więc tylko jeden wpis.
- Agent bez proszenia dodał przycisk „Nowa notatka”, edycję notatek z listy, zapis przez plik tymczasowy i `try/catch` z komunikatem błędu.
- Okna wyboru pliku (`SaveFileDialog`/`OpenFileDialog`, usuniętych w Avalonii 12) agent nie użył, więc projekt zbudował się bez błędu.
- Kod: nowe `Note.cs`, `NoteStorage.cs`, zmienione `MainWindow.axaml` i `MainWindow.axaml.cs`.

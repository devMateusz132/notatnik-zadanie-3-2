# Runda 2 — powtórka (ta sama prośba, bez żadnej zmiany)

## Prośba

Dokładnie ta sama co w `runda-2.md`: ten sam tekst, ten sam wstęp o katalogu projektu, świeży wątek, kod wyjściowy to znów czysty szablon.

## Co powstało na dysku

Jeden plik `notatki.md` w folderze projektu (te same dwie notatki):

```markdown
## 2026-12-08 13:27 — Pomysł na ćwiczenie — zażółć gęślą jaźń

minutnik z historią sesji

## 2026-12-08 13:27 — Zakupy

mleko
chleb
```

## Porównanie z pierwszym uruchomieniem rundy 2

**Plik na dysku: identyczny** (poza godziną). Te same nagłówki, puste linie i kolejność, UTF-8 bez BOM, końce linii LF, jeden `\n` na końcu.

**Kod: wyraźnie inny**, choć prośba była ta sama:

| | runda 2 | runda 2 — powtórka |
|---|---|---|
| model notatki | osobny plik `Note.cs` | rekord w `NoteStore.cs` |
| zapis | przez `notatki.md.tmp` + `File.Move` | `File.WriteAllText` wprost na `notatki.md` |
| linia treści wyglądająca jak nagłówek | tylko zgłoszona jako ograniczenie | zapisywana z `\` na początku (escapowanie) |
| okno | „Tytuł”, „Treść”, lista | dodatkowy nagłówek „Nowa notatka” nad formularzem |
| po zapisie | nowa notatka wstawiana na górę listy | lista wczytywana na nowo z pliku |

Wniosek: tam, gdzie prośba określała wynik (format pliku), oba uruchomienia dały to samo. Tam, gdzie milczała (jak bezpiecznie zapisać, jak potraktować dziwną treść, układ okna), model za każdym razem dopowiedział co innego.

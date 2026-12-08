# Runda 2 — prośba z formatem (zero-shot)

## Prośba

Prośba z rundy 1 plus dopisany blok formatu:

```
Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
zapisanych notatek. Notatki mają być zapisywane do pliku.

Notatki zapisuj do jednego pliku notatki.md w folderze projektu.

Format wpisu:

## 2026-09-08 14:32 — Tytuł notatki

treść notatki, może mieć kilka linii

Między wpisami pusta linia. Najnowsza notatka na górze pliku.

Polskie znaki mają zostać polskimi znakami.
```

## Co powstało na dysku

Jeden plik `notatki.md` w folderze projektu (te same dwie notatki co w rundzie 1):

```markdown
## 2026-12-08 13:18 — Pomysł na ćwiczenie — zażółć gęślą jaźń

minutnik z historią sesji

## 2026-12-08 13:18 — Zakupy

mleko
chleb
```

## Obserwacje

- Zgodnie z prośbą: jeden plik `notatki.md` w folderze projektu (agent szuka go, idąc w górę od `bin\Debug\net11.0` do `notatnik.csproj`).
- Nagłówek `## RRRR-MM-DD GG:MM — Tytuł`, pusta linia, treść, pusta linia między wpisami, najnowsza na górze.
- Polskie znaki są prawdziwymi znakami (UTF-8 bez BOM), a nie `\uXXXX` jak w rundzie 1.
- Obie notatki są w pliku. Każde „Zapisz” dodaje nową notatkę i czyści pola, więc nic nie zostaje nadpisane jak w rundzie 1.
- Agent sam dodał walidację pustego tytułu i pustej treści, `try/catch` z komunikatem oraz zapis przez plik `.tmp`.
- Agent sam zgłosił ograniczenie: linia treści wyglądająca jak nagłówek zostanie po wczytaniu potraktowana jako osobna notatka.
- Pierwsza próba tej rundy została odrzucona, bo agent przeczytał `rundy/runda-1.md` i „wiedział”, co poszło źle w rundzie 1. Od tej pory na czas pracy agenta folder `rundy/` jest wynoszony poza repo.

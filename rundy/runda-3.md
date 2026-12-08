# Runda 3 — prośba z jednym przykładem (one-shot)

## Prośba

Prośba z rundy 2 plus dołączony jeden przykładowy plik:

```
(… cała prośba z rundy 2 …)

Plik ma wyglądać dokładnie tak:

## 2026-09-08 14:32 — Zakupy

mleko

chleb

## 2026-09-07 09:15 — Pomysł na projekt

minutnik z historią sesji
```

## Co powstało na dysku

Jeden plik `notatki.md` w folderze projektu (te same dwie notatki co w rundach 1–2):

```markdown
## 2026-12-08 13:20 — Pomysł na ćwiczenie — zażółć gęślą jaźń

minutnik z historią sesji

## 2026-12-08 13:20 — Zakupy

mleko
chleb
```

## Obserwacje

- Plik jest **znak w znak taki sam jak w rundzie 2** (poza godziną). Opis formatu z rundy 2 był już na tyle dokładny, że jeden przykład nic w pliku nie zmienił.
- Przykład okazał się niejednoznaczny: między „mleko” i „chleb” jest pusta linia. Agent sam to zauważył i zapytał, czy każdą linię treści oddzielać pustą linią. Zostawił treść dokładnie taką, jaką wpisał użytkownik. Przykład uczy więc także tego, czego nie chciałem.
- Zmienił się kod: w rundzie 2 zapis szedł przez plik `.tmp` i `File.Move`, a teraz `File.WriteAllText` nadpisuje `notatki.md` bezpośrednio. Wynik na dysku jest ten sam, ale odporność na przerwany zapis jest mniejsza. Tego się nie zobaczy, patrząc tylko na plik.
- `Note` jest teraz rekordem w `NoteStore.cs`, a nie osobnym plikiem.
- UTF-8 bez BOM, LF, polskie znaki poprawne.

# Runda 4 — prośba z trzema przykładami (few-shot)

## Prośba

Prośba z rundy 2 plus trzy celowo różne przykłady: jednolinijkowy, wielolinijkowy oraz z polskimi znakami i myślnikiem w tytule.

```
(… cała prośba z rundy 2 …)

Plik ma wyglądać dokładnie tak:

## 2026-09-09 18:05 — Zadzwonić do mamy

w sobotę przed dwunastą

## 2026-09-08 14:32 — Lista na weekend

kupić baterie do pilota
oddać książkę do biblioteki
umyć rower

## 2026-09-07 09:15 — Źródła do pracy — część pierwsza

przeczytać rozdział o żółwiach błotnych
```

## Co powstało na dysku

Jeden plik `notatki.md` w folderze projektu (te same dwie notatki co w poprzednich rundach):

```markdown
## 2026-12-08 13:22 — Pomysł na ćwiczenie — zażółć gęślą jaźń

minutnik z historią sesji

## 2026-12-08 13:22 — Zakupy

mleko
chleb
```

## Obserwacje

- Plik jest znak w znak taki sam jak w rundach 2 i 3. Format był „dowieziony” już opisem z rundy 2, a przykłady go nie zmieniły, tylko potwierdziły.
- Przykłady usunęły wątpliwość z rundy 3: wielolinijkowa treść bez pustych linii między wierszami. Agent nie musiał już o nic pytać.
- Myślnik w tytule nie psuje formatu. Agent sam zabezpieczył przypadek, którego nikt nie wymienił: treść z linią wyglądającą jak nagłówek jest odrzucana, bo inaczej po wczytaniu notatka rozpadłaby się na dwie. Prawdopodobnie zainspirował go przykład z myślnikiem w tytule.
- Agent zmienił też `notatnik.csproj`: dopisał `AssemblyMetadata` ze ścieżką folderu projektu, a w razie jej braku szuka `.csproj` w górę katalogów. To zmiana poza zakresem prośby, ale niewielka i opisana w komentarzu. Przyjęta.
- Zapis przez `notatki.md.tmp` + `File.Move`, UTF-8 bez BOM, polskie znaki poprawne.
- **To jest format, który zostaje w ostatecznej wersji notatnika.**

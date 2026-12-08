# Próba dodatkowa — rada „Add context to improve performance” (Anthropic)

Sprawdzenie rady z zaleceń Anthropic, której nie było na lekcji: zamiast samego polecenia napisz modelowi, **po co** czegoś potrzebujesz. Model uogólni to na decyzje, których nie wymieniłeś.

## Prośba

Prośba z rundy 1 plus jeden akapit kontekstu. **Bez** opisu formatu i bez przykładów:

```
Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
zapisanych notatek. Notatki mają być zapisywane do pliku.

Kontekst: plik z notatkami będę też czytać i czasem poprawiać ręcznie w zwykłym
edytorze tekstu, a potem wrzucać go razem z projektem do repozytorium na GitHubie,
gdzie ma się dać go wygodnie przeczytać w przeglądarce. Piszę po polsku,
a najczęściej zaglądam do notatek, które dodałem ostatnio.
```

## Co powstało na dysku

`notatki.md` w folderze projektu (te same dwie notatki co w rundach):

```markdown
# Notatki

## Pomysł na ćwiczenie — zażółć gęślą jaźń
*2026-12-08 13:31*

minutnik z historią sesji

---

## Zakupy
*2026-12-08 13:31*

mleko
chleb

---
```

## Porównanie z rundą 1 (ta sama prośba bez kontekstu)

| | runda 1 | runda 1 + kontekst |
|---|---|---|
| plik | `%APPDATA%\notatnik\notatki.json` | `notatki.md` w folderze projektu |
| czytelny w edytorze / na GitHubie | nie (JSON, `ą` zamiast „ą”) | tak (Markdown) |
| polskie znaki | escapowane | prawdziwe (UTF-8 bez BOM) |
| najnowsza na górze | tylko w liście w aplikacji | w pliku i w liście |
| druga notatka | nadpisała pierwszą | obie zapisane |
| ręczne poprawki w pliku | nadpisywane przy zapisie | zachowane (plik czytany od nowa przy każdym zapisie) |

Nie podałem formatu, a z samych powodów („będę czytać w edytorze”, „GitHub”, „piszę po polsku”, „zaglądam do ostatnich”) model wyprowadził prawie wszystko, co w rundzie 2 trzeba było wypisać ręcznie. Agent zauważył też sam, że `.gitignore` wyklucza `notatki.md`, co kłóci się z „wrzucać do repozytorium”, i zapytał o to zamiast cicho zmieniać.

Kod tej próby nie wchodzi do wersji końcowej. Notatnik zostaje przy formacie z rundy 4, zgodnie z warunkami zadania.

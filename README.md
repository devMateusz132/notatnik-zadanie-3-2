# Notatnik — zadanie 3.2

## Powtórka rundy

Rundę 2 uruchomiłem drugi raz bez żadnej zmiany w prośbie ([runda-2-powtorka.md](rundy/runda-2-powtorka.md)).

**Plik `notatki.md` wyszedł identyczny jak za pierwszym razem**: te same nagłówki, puste linie, kolejność i kodowanie (UTF-8 bez BOM).

**Różnił się kod**:
- zapis szedł bezpośrednio przez `File.WriteAllText`, a nie przez plik tymczasowy i `File.Move`,
- linia treści wyglądająca jak nagłówek była escapowana `\` zamiast tylko zgłoszona jako ograniczenie,
- model notatki był rekordem w `NoteStore.cs`, a nie osobnym `Note.cs`,
- w oknie pojawił się dodatkowy nagłówek „Nowa notatka”.

Różnice w kodzie między rundami 2–4 są tej samej skali co różnice między dwoma uruchomieniami rundy 2, więc mogą w całości wynikać z niedeterminizmu modelu. Skoku między rundą 1 a 2 (JSON w `%AppData%` zamiast `notatki.md` w zamówionym formacie) tak wytłumaczyć się nie da.

## Rada od producenta modelu

**„Add context to improve performance”**: zamiast samego polecenia napisz modelowi, *dlaczego* czegoś chcesz.
Źródło: [Claude prompting best practices](https://platform.claude.com/docs/en/build-with-claude/prompt-engineering/claude-prompting-best-practices), odczytane 8 grudnia 2026.

Kiedy do jednozdaniowej prośby z rundy 1 dopisałem tylko powód („plik będę czytać w edytorze i na GitHubie, piszę po polsku, zaglądam do ostatnich notatek”), notatnik bez żadnego opisu formatu zaczął zapisywać czytelny `notatki.md` z polskimi znakami i najnowszą notatką na górze ([rada-kontekst.md](rundy/rada-kontekst.md)).

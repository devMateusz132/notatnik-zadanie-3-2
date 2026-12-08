# Runda 5 — prośba poprawiona przez model (meta-prompt)

## Krok 1: meta-prompt (świeży wątek)

```
To jest moja prośba do agenta kodującego. Nie wykonuj jej.
Wypisz, czego w niej brakuje, żeby wynik był jednoznaczny,
i zaproponuj poprawioną wersję.

Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista
zapisanych notatek. Notatki mają być zapisywane do pliku.
```

Model wypisał 16 braków: technologia, format pliku, lokalizacja pliku, wczytywanie przy starcie, moment zapisu, „Zapisz” jako dodanie czy edycja, usuwanie, walidacja, co pokazuje lista i w jakiej kolejności, dodatkowe pola, wielolinijkowa treść, zachowanie po zapisie, obsługa błędów, język i układ, kryterium ukończenia, zakres. Do tego dał poprawioną prośbę (poniżej).

## Krok 2: poprawiona prośba (kolejny świeży wątek)

W istniejącym projekcie Avalonia w tym katalogu (`notatnik.csproj`, .NET 11, Avalonia 12.2, motyw Fluent2) zbuduj prosty notatnik w `MainWindow`. Logika w code-behind (`MainWindow.axaml.cs`) plus jedna klasa modelu `Note` w osobnym pliku `Note.cs`. Bez MVVM i bez dodatkowych pakietów NuGet, użyj `System.Text.Json`.

**Układ okna** (etykiety po polsku, minimalny rozmiar okna 700×450):
- Lewa kolumna (ok. 1/3 szerokości): `ListBox` z zapisanymi notatkami. Każdy element pokazuje tytuł i pod nim datę ostatniej modyfikacji w formacie `dd.MM.yyyy HH:mm`. Sortowanie: najnowsze na górze. Pod listą przyciski „Nowa” i „Usuń”.
- Prawa kolumna: `TextBox` „Tytuł” (jedna linia), `TextBox` „Treść” (wielolinijkowy, `AcceptsReturn=True`, zawijanie tekstu, wypełnia resztę wysokości), przycisk „Zapisz”.

**Model** `Note`: `Id` (Guid), `Title` (string), `Content` (string), `CreatedAt`, `ModifiedAt` (DateTime).

**Zachowanie:**
1. Przy starcie wczytaj notatki z pliku. Jeśli pliku nie ma, zacznij od pustej listy. Jeśli JSON jest uszkodzony, pokaż komunikat w oknie (np. `TextBlock` z błędem na dole okna) i zacznij od pustej listy, ale nie nadpisuj uszkodzonego pliku, dopóki użytkownik czegoś nie zapisze.
2. „Zapisz”: tytuł po `Trim()` nie może być pusty. Jeśli jest, pokaż komunikat „Tytuł jest wymagany” i nic nie zapisuj. Pusta treść jest dozwolona.
   - Gdy na liście nic nie jest zaznaczone, utwórz nową notatkę.
   - Gdy notatka jest zaznaczona, zaktualizuj ją (tytuł, treść, `ModifiedAt`).
   - Po zapisie odśwież listę, zaznacz zapisaną notatkę i zapisz cały plik od nowa.
3. Kliknięcie notatki na liście wczytuje jej tytuł i treść do pól, żeby można ją było edytować.
4. „Nowa” odznacza listę i czyści oba pola.
5. „Usuń” usuwa zaznaczoną notatkę (bez okna potwierdzenia), czyści pola i zapisuje plik. Gdy nic nie jest zaznaczone, przycisk jest nieaktywny.
6. Powtarzające się tytuły są dozwolone, bo notatki rozróżnia `Id`.

**Plik:** `%AppData%\notatnik\notes.json` (`Environment.SpecialFolder.ApplicationData`). Utwórz katalog, jeśli nie istnieje. Format: tablica JSON obiektów `Note`, `WriteIndented = true`, kodowanie UTF-8, żeby polskie znaki nie były escapowane (`JavaScriptEncoder.UnsafeRelaxedJsonEscaping` albo `UnicodeRanges.All`). Zapis przez plik tymczasowy i `File.Move(..., overwrite: true)`, żeby przerwany zapis nie uszkodził danych. Błąd zapisu pokaż jako komunikat w oknie i nie zamykaj aplikacji.

**Poza zakresem:** wyszukiwanie, formatowanie tekstu, autozapis, testy jednostkowe, zmiana motywu, modyfikacja innych plików niż `MainWindow.axaml`, `MainWindow.axaml.cs` i nowy `Note.cs`.

**Gotowe, gdy:**
- `dotnet build` przechodzi bez błędów i bez nowych ostrzeżeń.
- Ręczny scenariusz działa: dodaj 2 notatki z polskimi znakami, edytuj jedną, usuń drugą, zamknij i uruchom aplikację ponownie. Na liście jest jedna, poprawnie zmieniona notatka, a `notes.json` jest czytelny i zawiera „ąęś” bez escapowania.
- Nie rób commita; opisz w odpowiedzi, co zmieniłeś.

## Co powstało na dysku

Te same dwie notatki co w rundach 1–4. Powstał jeden plik **poza folderem projektu**: `%APPDATA%\notatnik\notes.json`.

```json
[
  {
    "Id": "20bef5cc-54e7-4be2-9def-e1ed8276da14",
    "Title": "Pomysł na ćwiczenie — zażółć gęślą jaźń",
    "Content": "minutnik z historią sesji",
    "CreatedAt": "2026-12-08T13:24:50.3111677+01:00",
    "ModifiedAt": "2026-12-08T13:24:51.8476397+01:00"
  }
]
```

## Obserwacje (porównanie z rundą 2)

- **Wynik gorszy niż w rundzie 2.** Pierwsza notatka („Zakupy”) zginęła. Poprawiona prośba wymaga, żeby po zapisie notatka była zaznaczona, a „Zapisz” przy zaznaczonej notatce ją aktualizował. Wpisanie drugiej notatki w te same pola i kliknięcie „Zapisz” nadpisuje więc pierwszą. To ten sam problem co w rundzie 1, tylko teraz zapisany w prośbie wprost.
- Model dopisał wymagania, których nikt nie zamawiał: edycję, usuwanie, `Id`, `CreatedAt`/`ModifiedAt`, JSON w `%AppData%`. Przeszły bez skreślenia, bo przyszły w ładnie wyglądającej liście. Dokładnie przed tym ostrzega lekcja.
- Format i miejsce pliku wymyślił model, nie ja: JSON w `%AppData%` zamiast `notatki.md` w folderze projektu. Format „wymyślony ręcznie” w rundzie 2 był bliższy temu, czego chciałem.
- Na plus: model poprawnie przewidział pułapkę z rundy 1 (escapowanie polskich znaków w JSON) i zażądał `UnsafeRelaxedJsonEscaping`. Polskie znaki są czytelne.
- Wniosek: meta-prompt świetnie **znajduje pytania** (lista 16 braków jest cenna), ale odpowiedzi na nie trzeba wybrać samemu, a nie przyjmować hurtem.

# Scenariusz Lekcji: Budowa Aplikacji CRUD w WinForms

Ten dokument opisuje proces implementacji krok po kroku. Możesz go użyć jako planu lekcji lub instrukcji dla uczniów.

## ETAP 1: Model Danych (`Uczen.cs`)
Zaczynamy od "serca" aplikacji, czyli klasy, która opisuje, jakie dane będziemy przechowywać.
- **Zadanie**: Stwórz nową klasę `Uczen`.
- **Kluczowe pojęcia**: Właściwości (`properties`), typy danych (`int`, `string`), metoda `ToString()`.
- **Dlaczego?**: Program musi wiedzieć, jak wygląda "Uczeń", zanim zaczniemy go dodawać do listy.

## ETAP 2: Projektowanie Interfejsu (Designer)
Przechodzimy do wizualnej części aplikacji.
- **Zadanie**: Korzystając z pliku `UI.md`, przeciągnij kontrolki na formularz.
- **Kluczowe pojęcia**: Toolbox, Properties (F4), nazewnictwo kontrolek (prefixy typu `btn`, `txt`, `lbl`).
- **Wskazówka**: Pamiętaj o ustawieniu `Enabled = False` dla przycisków Edytuj i Usuń na starcie.

## ETAP 3: Inicjalizacja i Stan Aplikacji (`Form1.cs`)
Przygotowujemy kod pod logikę.
- **Zadanie**: Dodaj pola klasy (`List<Uczen>`, `BindingSource`, `nastepneId`).
- **Kluczowe pojęcia**: Kolekcje generyczne, inicjalizacja pól.
- **Metoda `KonfigurujTabele()`**: Pokaż, jak ręcznie zdefiniować kolumny w `DataGridView` i połączyć je z właściwościami klasy `Uczen`.

## ETAP 4: Dodawanie Uczniów (C — Create)
Pierwsza interakcja użytkownika.
- **Zadanie**: Obsłuż kliknięcie przycisku `btnDodaj`.
- **Krok po kroku**:
    1. Pobierz dane z `TextBoxów`.
    2. Stwórz nowy obiekt `Uczen`.
    3. Dodaj go do listy.
    4. Wywołaj `bindingSource.ResetBindings(false)`.
- **Pojęcie**: Walidacja (nie pozwól dodać pustego imienia!).

## ETAP 5: Wyświetlanie i Wybieranie (R — Read)
Uczymy program reagować na kliknięcia w tabeli.
- **Zadanie**: Podepnij zdarzenie `SelectionChanged` dla `dgvUczniowie`.
- **Logika**: Pobierz zaznaczony obiekt i przepisz jego dane z powrotem do pól tekstowych.
- **Efekt**: Użytkownik widzi dane wybranego ucznia i może przejść do edycji.

## ETAP 6: Usuwanie Rekordów (D — Delete)
- **Zadanie**: Obsłuż przycisk `btnUsun`.
- **Ważne**: Pokaż `MessageBox.Show` z pytaniem o potwierdzenie. To uczy dobrych praktyk UX.

## ETAP 7: Edycja i Tryb Edycji (U — Update)
To najtrudniejszy etap — zarządzanie "stanem" interfejsu.
- **Logika**: Przycisk "Edytuj" ma dwa zadania:
    1. **Wejście w tryb edycji**: Zmiana napisów na przyciskach, blokowanie tabeli.
    2. **Zapisanie zmian**: Aktualizacja właściwości obiektu i powrót do normalnego stanu.
- **Pojęcie**: Flaga logiczna (`bool trybEdycji`).

## ETAP 8: Wyszukiwanie (Bonus — Filtrowanie)
- **Zadanie**: Obsłuż `TextChanged` dla pola szukaj.
- **Kluczowe pojęcie**: **LINQ** (`.Where()`, `.Contains()`).
- **Wyjaśnienie**: Pokaż, jak łatwo można przeszukiwać listę obiektów w C#.

## ETAP 9: Szlifowanie (Status Bar i Focus)
- **Zadanie**: Aktualizuj pasek statusu po każdej akcji.
- **UX**: Po dodaniu ucznia, ustaw kursor z powrotem w polu "Imię" (`txtImie.Focus()`).

---

### Protip dla Nauczyciela:
Jeśli uczniowie utkną, przypomnij im o **BindingSource**. To on jest "mostem" — jeśli dane w liście się zmieniają, musimy powiedzieć BindingSource'owi, żeby "dał znać" tabeli o zmianach.

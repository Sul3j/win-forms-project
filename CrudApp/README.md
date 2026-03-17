# CrudApp — System Zarządzania Uczniami (WinForms)

Prosta aplikacja edukacyjna typu CRUD (Create, Read, Update, Delete) napisana w języku C# przy użyciu technologii Windows Forms. Projekt demonstruje podstawy pracy z obiektami, listami, zdarzeniami oraz interfejsem graficznym.

## 🚀 Funkcje aplikacji

- **Dodawanie (Create)**: Wprowadzanie nowych uczniów do bazy (pamięć RAM).
- **Odczyt (Read)**: Wyświetlanie listy uczniów w tabeli oraz szczegółów po kliknięciu.
- **Edycja (Update)**: Możliwość zmiany danych istniejącego ucznia.
- **Usuwanie (Delete)**: Usuwanie rekordów z potwierdzeniem.
- **Wyszukiwanie**: Filtrowanie listy uczniów w czasie rzeczywistym po imieniu, nazwisku lub przedmiocie.

## 🏗️ Architektura projektu

Projekt składa się z trzech głównych plików:

1.  **`Uczen.cs`**: Klasa modelowa (POCO) reprezentująca dane ucznia.
2.  **`Form1.cs`**: Główna logika aplikacji, obsługa zdarzeń i interakcja z UI.
3.  **`Form1.Designer.cs`**: Kod definiujący wygląd i rozmieszczenie kontrolek (generowany automatycznie).

## 🎓 Co ten projekt uczy?

1.  **Programowanie obiektowe**: Tworzenie klas, właściwości i metod.
2.  **Kolekcje**: Praca z `List<T>` jako tymczasową bazą danych.
3.  **Data Binding**: Mechanizm łączący kod (`BindingSource`) z widokiem (`DataGridView`).
4.  **Obsługa zdarzeń**: Reagowanie na kliknięcia przycisków i zmiany w polach tekstowych.
5.  **LINQ**: Wykorzystanie zapytań do filtrowania danych (`Where`, `ToList`).
6.  **Walidacja**: Sprawdzanie poprawności wprowadzonych danych przez użytkownika.

## 🛠️ Jak uruchomić?

1. Otwórz projekt w **Visual Studio 2022**.
2. Upewnij się, że masz zainstalowane środowisko **.NET 10.0** (lub nowsze).
3. Naciśnij `F5`, aby skompilować i uruchomić aplikację.

---

*Projekt stworzony do celów dydaktycznych.*

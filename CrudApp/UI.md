# Jak stworzyć UI projektu (Windows Forms Designer)

Poniżej znajdziesz listę kontrolek (Controls), które musisz dodać w Designerze Visual Studio, aby odtworzyć wygląd aplikacji.

## 1. Ustawienia Formularza (Form1)
- **Text**: `CRUD — Lista uczniów`
- **StartPosition**: `CenterScreen`
- **ClientSize**: `750, 520`

## 2. Pola do wprowadzania danych (Lado lewe)

| Kontrolka (Type) | Nazwa (Name) | Właściwość Text / Value | Opis |
| :--- | :--- | :--- | :--- |
| **Label** | `lblImie` | `Imię:` | Etykieta |
| **TextBox** | `txtImie` | *(puste)* | Wpisujemy imię |
| **Label** | `lblNazwisko` | `Nazwisko:` | Etykieta |
| **TextBox** | `txtNazwisko` | *(puste)* | Wpisujemy nazwisko |
| **Label** | `lblPrzedmiot` | `Przedmiot:` | Etykieta |
| **TextBox** | `txtPrzedmiot` | *(puste)* | Wpisujemy przedmiot |
| **Label** | `lblOcena` | `Ocena:` | Etykieta |
| **NumericUpDown** | `nudOcena` | `Min: 1, Max: 6, Val: 3` | Wybór oceny |

## 3. Przyciski akcji (Środek)

| Kontrolka (Type) | Nazwa (Name) | Właściwość Text | Opis |
| :--- | :--- | :--- | :--- |
| **Button** | `btnDodaj` | `Dodaj` | Tworzy nowy rekord |
| **Button** | `btnEdytuj` | `Zapisz zmiany` | Edytuje lub Zapisuje (Enabled: False) |
| **Button** | `btnUsun` | `Usuń` | Kasuje rekord (Enabled: False) |
| **Button** | `btnAnuluj` | `Anuluj` | Wychodzi z edycji (Enabled: False) |

## 4. Wyszukiwanie (Góra, Prawa strona)

| Kontrolka (Type) | Nazwa (Name) | Właściwość Text | Opis |
| :--- | :--- | :--- | :--- |
| **Label** | `lblSzukaj` | `Szukaj:` | Etykieta |
| **TextBox** | `txtSzukaj` | *(puste)* | Filtruje listę na żywo |

## 5. Tabela danych (Dół)

| Kontrolka (Type) | Nazwa (Name) | Właściwości |
| :--- | :--- | :--- |
| **DataGridView** | `dgvUczniowie` | `SelectionMode: FullRowSelect`, `AllowUserToAddRows: False`, `ReadOnly: True` |

*Ważne: Kolumny w tabeli zostaną dodane automatycznie w kodzie w metodzie `KonfigurujTabele()`.*

## 6. Pasek stanu (Dół formularza)

| Kontrolka (Type) | Nazwa (Name) | Właściwość Text |
| :--- | :--- | :--- |
| **StatusStrip** | `statusStrip` | *(kontener)* |
| **ToolStripStatusLabel** | `lblStatus` | `Gotowy. Liczba uczniów: 0` |

---

### Wskazówka dla uczniów:
Wszystkie te kontrolki możesz przeciągnąć z **Toolboxa** na formularz. Aby zmienić ich nazwę (Name) lub napis (Text), użyj okna **Properties** (F4).

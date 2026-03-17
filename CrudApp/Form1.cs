namespace CrudApp;

public partial class Form1 : Form
{
    // =========================================================================
    //  POLA KLASY (STAN APLIKACJI)
    // =========================================================================

    // Lista przechowująca obiekty klasy Uczen. Działa jak prosta baza danych w RAM.
    private readonly List<Uczen> uczniowie = new();

    // BindingSource to "pośrednik" między naszą listą a tabelą (DataGridView).
    // Pozwala na łatwe odświeżanie i filtrowanie widoku bez ręcznej edycji tabeli.
    private readonly BindingSource bindingSource = new();

    // Licznik do generowania unikalnych numerów ID dla każdego nowego ucznia.
    private int nastepneId = 1;

    // Flaga określająca, czy użytkownik jest w trakcie edycji istniejącego ucznia.
    private bool trybEdycji = false;

    public Form1()
    {
        // Ta metoda jest generowana automatycznie przez Visual Studio (tworzy kontrolki).
        InitializeComponent();
        
        // Wywołujemy nasze własne metody konfigurujące aplikację przy starcie.
        KonfigurujTabele();
        PodepnijZdarzenia();
    }

    // =====================================================
    //  KONFIGURACJA TABELI (DataGridView)
    // =====================================================
    private void KonfigurujTabele()
    {
        // 1. Wyłączamy automatyczne generowanie kolumn, bo chcemy mieć nad nimi pełną kontrolę.
        dgvUczniowie.AutoGenerateColumns = false;

        // 2. Definiujemy kolumny, określając:
        //    DataPropertyName -> z którą właściwością klasy 'Uczen' ma się łączyć kolumna.
        //    HeaderText      -> co ma być napisane na nagłówku kolumny.
        dgvUczniowie.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Id", HeaderText = "ID", Width = 50, FillWeight = 10
        });
        dgvUczniowie.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Imie", HeaderText = "Imię"
        });
        dgvUczniowie.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Nazwisko", HeaderText = "Nazwisko"
        });
        dgvUczniowie.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Przedmiot", HeaderText = "Przedmiot"
        });
        dgvUczniowie.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Ocena", HeaderText = "Ocena", Width = 60, FillWeight = 10
        });

        // 3. Łączymy: Lista -> BindingSource -> DataGridView
        bindingSource.DataSource = uczniowie;
        dgvUczniowie.DataSource = bindingSource;
    }

    // =====================================================
    //  PODPINANIE ZDARZEŃ (EVENTS)
    // =====================================================
    private void PodepnijZdarzenia()
    {
        // Tutaj "mówimy" programowi, która metoda ma się wykonać po akcji użytkownika.
        btnDodaj.Click += BtnDodaj_Click;
        btnEdytuj.Click += BtnEdytuj_Click;
        btnUsun.Click += BtnUsun_Click;
        btnAnuluj.Click += BtnAnuluj_Click;

        // SelectionChanged wykona się za każdym razem, gdy klikniemy inny wiersz w tabeli.
        dgvUczniowie.SelectionChanged += DgvUczniowie_SelectionChanged;

        // TextChanged pozwala na reagowanie na każdą literkę wpisaną w wyszukiwarkę.
        txtSzukaj.TextChanged += TxtSzukaj_TextChanged;
    }

    // =====================================================
    //  C — CREATE (Dodawanie nowego ucznia)
    // =====================================================
    private void BtnDodaj_Click(object? sender, EventArgs e)
    {
        // Najpierw sprawdzamy, czy wszystkie dane są wpisane.
        if (!ZwalidujFormularz()) return;

        // Tworzymy nową "instancję" (obiekt) klasy Uczen i wypełniamy ją danymi z formularza.
        var nowyUczen = new Uczen
        {
            Id = nastepneId++, // Przypisujemy ID i zwiększamy licznik o 1
            Imie = txtImie.Text.Trim(),
            Nazwisko = txtNazwisko.Text.Trim(),
            Przedmiot = txtPrzedmiot.Text.Trim(),
            Ocena = (int)nudOcena.Value
        };

        // Dodajemy nowo utworzony obiekt do naszej listy.
        uczniowie.Add(nowyUczen);

        // Wywołujemy metody pomocnicze, aby odświeżyć widok i wyczyścić pola.
        OdswiezTabele();
        WyczyscFormularz();
        UstawStatus($"Dodano ucznia: {nowyUczen.Imie} {nowyUczen.Nazwisko}");
    }

    // =====================================================
    //  R — READ (Odczyt danych z tabeli do pól tekstowych)
    // =====================================================
    private void DgvUczniowie_SelectionChanged(object? sender, EventArgs e)
    {
        // Jeśli jesteśmy w trakcie edycji, nie chcemy, aby klikanie w tabeli zmieniało nam dane w polach.
        if (trybEdycji) return;

        // Pobieramy zaznaczony obiekt z tabeli przez BindingSource.
        if (dgvUczniowie.CurrentRow?.DataBoundItem is Uczen zaznaczony)
        {
            // Przepisujemy dane z obiektu do kontrolek UI (pól tekstowych itp.).
            txtImie.Text = zaznaczony.Imie;
            txtNazwisko.Text = zaznaczony.Nazwisko;
            txtPrzedmiot.Text = zaznaczony.Przedmiot;
            nudOcena.Value = zaznaczony.Ocena;

            // Odblokowujemy przyciski operacji na wybranym uczniu.
            btnEdytuj.Enabled = true;
            btnUsun.Enabled = true;
        }
        else
        {
            // Jeśli nic nie jest zaznaczone (np. po usunięciu), blokujemy przyciski.
            btnEdytuj.Enabled = false;
            btnUsun.Enabled = false;
        }
    }

    // =====================================================
    //  U — UPDATE (Edycja i zapisywanie zmian)
    // =====================================================
    private void BtnEdytuj_Click(object? sender, EventArgs e)
    {
        // Sprawdzamy, czy w ogóle mamy kogo edytować.
        if (dgvUczniowie.CurrentRow?.DataBoundItem is not Uczen wybrany) return;

        if (!trybEdycji)
        {
            // ETAP 1: Przejście w tryb edycji
            trybEdycji = true;
            btnEdytuj.Text = "💾 Zapisz";
            btnAnuluj.Enabled = true;
            btnDodaj.Enabled = false;
            btnUsun.Enabled = false;
            dgvUczniowie.Enabled = false; // Blokujemy tabelę, aby użytkownik nie zmienił wybranego ucznia w trakcie edycji.
            UstawStatus("Tryb edycji — zmień dane i kliknij Zapisz.");
        }
        else
        {
            // ETAP 2: Zapisywanie wprowadzonych zmian
            if (!ZwalidujFormularz()) return;

            // Nadpisujemy właściwości obiektu nowymi wartościami z pól tekstowych.
            wybrany.Imie = txtImie.Text.Trim();
            wybrany.Nazwisko = txtNazwisko.Text.Trim();
            wybrany.Przedmiot = txtPrzedmiot.Text.Trim();
            wybrany.Ocena = (int)nudOcena.Value;

            ZakonczTrybEdycji();
            OdswiezTabele();
            UstawStatus($"Zaktualizowano ucznia: {wybrany.Imie} {wybrany.Nazwisko}");
        }
    }

    // =====================================================
    //  D — DELETE (Usuwanie rekordu)
    // =====================================================
    private void BtnUsun_Click(object? sender, EventArgs e)
    {
        if (dgvUczniowie.CurrentRow?.DataBoundItem is not Uczen wybrany) return;

        // Zawsze warto zapytać użytkownika przed usunięciem danych!
        var wynik = MessageBox.Show(
            $"Czy na pewno chcesz usunąć ucznia {wybrany.Imie} {wybrany.Nazwisko}?",
            "Potwierdzenie usunięcia",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (wynik == DialogResult.Yes)
        {
            // Usuwamy obiekt z naszej głównej listy.
            uczniowie.Remove(wybrany);
            
            OdswiezTabele();
            WyczyscFormularz();
            UstawStatus($"Usunięto ucznia: {wybrany.Imie} {wybrany.Nazwisko}");
        }
    }

    // =====================================================
    //  ANULUJ (Powrót do normalnego stanu bez zapisu)
    // =====================================================
    private void BtnAnuluj_Click(object? sender, EventArgs e)
    {
        ZakonczTrybEdycji();
        // Wywołujemy zdarzenie zmiany zaznaczenia, aby pola tekstowe wróciły do pierwotnych wartości z obiektu.
        DgvUczniowie_SelectionChanged(null, EventArgs.Empty);
        UstawStatus("Anulowano edycję.");
    }

    // =====================================================
    //  WYSZUKIWANIE (Filtrowanie "w locie")
    // =====================================================
    private void TxtSzukaj_TextChanged(object? sender, EventArgs e)
    {
        // Każda zmiana tekstu wywołuje odświeżenie tabeli, która bierze pod uwagę frazę wyszukiwania.
        OdswiezTabele();
    }

    // =========================================================================
    //  METODY POMOCNICZE (LOGIKA UI)
    // =========================================================================

    /// <summary>
    /// Sprawdza, czy pola w formularzu są poprawnie wypełnione.
    /// </summary>
    private bool ZwalidujFormularz()
    {
        if (string.IsNullOrWhiteSpace(txtImie.Text))
        {
            MessageBox.Show("Podaj imię ucznia.", "Brak danych", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtImie.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtNazwisko.Text))
        {
            MessageBox.Show("Podaj nazwisko ucznia.", "Brak danych", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtNazwisko.Focus();
            return false;
        }
        if (string.IsNullOrWhiteSpace(txtPrzedmiot.Text))
        {
            MessageBox.Show("Podaj przedmiot.", "Brak danych", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPrzedmiot.Focus();
            return false;
        }
        return true;
    }

    /// <summary>
    /// Czyści pola formularza do stanu domyślnego.
    /// </summary>
    private void WyczyscFormularz()
    {
        txtImie.Clear();
        txtNazwisko.Clear();
        txtPrzedmiot.Clear();
        nudOcena.Value = 3;
        btnEdytuj.Enabled = false;
        btnUsun.Enabled = false;
        txtImie.Focus();
    }

    /// <summary>
    /// Kluczowa metoda — aktualizuje to, co widzi użytkownik w tabeli.
    /// Uwzględnia aktualny filtr wyszukiwania.
    /// </summary>
    private void OdswiezTabele()
    {
        string fraza = txtSzukaj.Text.Trim().ToLower();

        if (string.IsNullOrEmpty(fraza))
        {
            // Brak szukania -> pokazujemy wszystkich uczniów.
            bindingSource.DataSource = uczniowie;
        }
        else
        {
            // Jest fraza -> filtrujemy listę używając LINQ.
            bindingSource.DataSource = uczniowie
                .Where(u =>
                    u.Imie.ToLower().Contains(fraza) ||
                    u.Nazwisko.ToLower().Contains(fraza) ||
                    u.Przedmiot.ToLower().Contains(fraza))
                .ToList();
        }

        // ResetBindings mówi kontrolce: "Dane się zmieniły, narysuj się od nowa".
        bindingSource.ResetBindings(false);
        UstawStatus($"Gotowy. Liczba uczniów: {uczniowie.Count} (Znaleziono: {bindingSource.Count})");
    }

    /// <summary>
    /// Przywraca stan przycisków i UI po zakończeniu edycji.
    /// </summary>
    private void ZakonczTrybEdycji()
    {
        trybEdycji = false;
        btnEdytuj.Text = "Zapisz zmiany";
        btnEdytuj.Enabled = true;
        btnAnuluj.Enabled = false;
        btnDodaj.Enabled = true;
        btnUsun.Enabled = true;
        dgvUczniowie.Enabled = true;
    }

    /// <summary>
    /// Wyświetla komunikat na pasku statusu u dołu okna.
    /// </summary>
    private void UstawStatus(string tekst)
    {
        lblStatus.Text = tekst;
    }
}

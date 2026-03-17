namespace CrudApp;

/// <summary>
/// Model danych — klasa reprezentująca jednego ucznia.
/// To jest nasz "szablon", według którego będziemy tworzyć obiekty.
/// </summary>
public class Uczen
{
    // Unikalny identyfikator ucznia (klucz główny)
    public int Id { get; set; }

    // Imię ucznia (domyślnie pusty ciąg znaków, aby uniknąć błędów null)
    public string Imie { get; set; } = "";

    // Nazwisko ucznia
    public string Nazwisko { get; set; } = "";

    // Nazwa przedmiotu, z którego uczeń otrzymał ocenę
    public string Przedmiot { get; set; } = "";

    // Ocena ucznia (liczba całkowita)
    public int Ocena { get; set; }

    /// <summary>
    /// Nadpisujemy metodę ToString, aby ułatwić debugowanie 
    /// i wyświetlanie danych w konsoli lub innych kontrolkach.
    /// </summary>
    public override string ToString() => $"{Imie} {Nazwisko} — {Przedmiot}: {Ocena}";
}

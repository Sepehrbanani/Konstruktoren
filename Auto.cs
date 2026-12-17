public class Auto
{
    public string Marke;
    public int PS;
    public bool HatKlima;

    // Haupt-Konstruktor
    public Auto(string marke, int ps, bool hatKlima)
    {
        Marke = marke;
        PS = ps;
        HatKlima = hatKlima;
    }

    // Konstruktor-Verkettung
    public Auto(string marke, int ps) : this(marke, ps, false)
    {
    }

    public Auto(string marke) : this(marke, 100, false)
    {
    }
}
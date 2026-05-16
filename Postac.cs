namespace Postacie; 


class Postac
{
    public string Imie { get; }
    public int PunktyZycia { get; private set; }
    public int Poziom { get; set; }

    public Postac(string imie, int punktyZycia)
    {
        Imie = imie;
        PunktyZycia = punktyZycia;
    }


    public void LeczSie()
    {
        PunktyZycia = PunktyZycia + 10;

        Console.WriteLine($"Uleczyłeś się za 10 HP");
        Console.WriteLine($"Teraz masz  {PunktyZycia}");
    }

    public void PrzedstawSie()
    {
        Console.WriteLine($"Jestem {Imie}, mam {PunktyZycia} HP i {Poziom} LVL!");
    }

    public void Atakuj()
    {
        Console.WriteLine($"Zaatakowałeś wroga za 25 HP");
    }

}


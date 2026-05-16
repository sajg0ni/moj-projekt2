using Postacie;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp4;



public class Gra
{
    List<Postac> listagraczy = new List<Postac>();


    public void Uruchom()
    {
        for (int i = 0; i < 10000000; i++)
        {
            var funkcja = Console.ReadLine();
            if (funkcja == "Koniec")
            {
                Console.WriteLine("-----------");
                Console.WriteLine("O to lista obecnych graczy na serwerze!");

                foreach (Postac costam in listagraczy)
                {
                    Console.WriteLine($"{costam.Imie}: {costam.PunktyZycia}");
                }
                break;
            }
            else if (funkcja == "Zapisz")
            {
                Zapisz();
            }
            else if (funkcja == "Odczyt")
            {
                Odczyt();
            }


            else if (funkcja == "Nowa Postac")
            {
                Console.WriteLine("Podaj nazwę swojej postaci!");
                Console.WriteLine("-----------");
                string imie = Console.ReadLine();
                Console.WriteLine("Teraz wybierz klasę!");
                Console.WriteLine("Jeżeli chcesz grać Magiem wpisz - Mag");
                Console.WriteLine("Jeżeli chcesz grać Wojownikiem wpisz - Wojownik");
                Console.WriteLine("Jezeli chcesz zakończyć kreowanie postaci wpisz - Koniec");
                Console.WriteLine("-----------");
                string slowo = Console.ReadLine();

                if (slowo == "Mag")
                {
                    Mag Mag2 = new Mag($"{imie}", 100);
                    listagraczy.Add(Mag2);
                    Console.WriteLine("Gratuluję! Wybrałeś klasę Mag");
                    Console.WriteLine("-----------");


                }
                else if (slowo == "Wojownik")
                {
                    Wojownik Wojownik2 = new Wojownik($"{imie}", 100);
                    listagraczy.Add(Wojownik2);
                    Console.WriteLine("Gratuluję! Wybrałeś klasę Wojownik");
                    Console.WriteLine("-----------");

                }
                Console.WriteLine($"Gratuluję utworzenia postaci! Twoja klasa to {slowo}, a twoja nazwa to {imie}");
                Console.WriteLine("Teraz wpisz 'Koniec' aby zakończyć kreowanie postaci lub Wpisz ponownie 'Nowa Postac', aby zakończyć kreowanie postaci");

            }
            else if (funkcja == "Wyswietl")
            {
                Console.WriteLine("O to twoje postacie");
                foreach (Postac costam in listagraczy)
                {
                    Console.WriteLine($"{costam.Imie}: {costam.PunktyZycia}");
                }
            }


        }
    }
    public void PokazMenu()
    {

        Console.WriteLine("===MENU===");
        Console.WriteLine("Wpisz 'Wyswietl', aby wyświetlić utworzone postacie");
        Console.WriteLine("Wpisz 'Nowa Postac', aby utworzyc nową postać");
        Console.WriteLine("Wpisz 'Koniec' aby zakończyć kreowanie postaci");
    }

    public void Zapisz()
    {


        Console.WriteLine("Podaj nazwę twojego zapisu");
        var costamm = Console.ReadLine();
        Console.WriteLine("-----------");


        try
        {
            using (StreamWriter sw = new StreamWriter("plik.txt"))
            {
                foreach (Postac ZapisanePostacie in listagraczy)
                {
                    sw.WriteLine($"{ZapisanePostacie.Imie}: {ZapisanePostacie.PunktyZycia}");

                }
            }
        }

        catch (IOException r)
        {
            Console.WriteLine($"Błąd zapisu: {r.Message}");
        }
    }




    public void Odczyt()
    {
        try
        {

            //string imie = Console.ReadLine();
            using (StreamReader reader = new StreamReader("plik.txt"))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                    var czesci = line.Split(": ");
                    int punktyZycia = int.Parse(czesci[1]);
                    string imie = czesci[0];
                    Postac szpont = new Wojownik(imie, punktyZycia);
                    listagraczy.Add(szpont);
                }
            }
        }

        catch (FileNotFoundException e)
        {
            Console.WriteLine($"plik nie został znaleziony: {e.Message}");
        }
        catch (IOException e)
        {
            Console.WriteLine($"Błąd odczytu pliku: {e.Message}");

        }
    }
}

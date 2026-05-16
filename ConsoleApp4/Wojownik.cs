using Postacie;
using System;
using System.Collections.Generic;
using System.Text;


namespace Postacie
{
    public class Wojownik : Postac
    {
    public Wojownik(string imie, int punktyZycia) : base(imie, punktyZycia)
    {
    }

    public int Sila {  get; set; }
        
        public override void Atakuj ()
        {
            Console.WriteLine($"{Imie} atakuje mieczem!");
        }
    public Bron Miecz {  get; set; }
    
    }
}


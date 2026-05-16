using System;
using System.Collections.Generic;
using System.Text;

namespace Postacie
{
    public class Mag : Postac, ILatajacy
    {
        public Mag(string imie, int punktyZycia) : base(imie, punktyZycia)
        {
        }

        public int Mana {  get; set; }
        public Bron Rozdzka { get; set; }

        public override void Atakuj()
        {
            Console.WriteLine($"{Imie} rzuca zaklęcie");
        }
        public void Lec()
        {
            Console.WriteLine("Mag leci nad górami.");
        }
    }
}

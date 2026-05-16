using ConsoleApp4;
using Postacie;
using System.IO;

var linie = "Olek: 100";
var czesci = linie.Split(": ");
string imie = czesci[0];
string punktyZycia = czesci[1];
Console.WriteLine(imie);
Console.WriteLine(punktyZycia);










Gra Wojownicy = new Gra();
Wojownicy.Odczyt();
Wojownicy.PokazMenu();
Wojownicy.Uruchom();

//Postac gracz = new Postac("Oliwier", 100);
//Wojownik Wojownik1 = new Wojownik("Geralt", 100);
//Mag Mag1 = new Mag("Harry Potter", 100);
//listagraczy.Add(gracz);
//listagraczy.Add(Wojownik1);
//listagraczy.Add(Mag1);
string Magiem = "Magiem";
Bron Miecz = new Bron();
Wojownik Rycerz = new Wojownik("Rycerz1", 100);
Rycerz.Broń = Miecz;






//gracz.Poziom = 153;

//gracz.PrzedstawSie();

//gracz.Atakuj();

//gracz.LeczSie();


  








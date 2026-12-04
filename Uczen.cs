using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;

namespace WyszukiwarkaUczniow
{
    public class Uczen
    {
        private string imie;
        private string nazwisko;
        private int matematyka;
        private int polski;
        private int angielski;

        public string Imie => imie;
        public string Nazwisko => nazwisko;
        public double Srednia => ObliczSrednia();

        public Uczen(string imie, string nazwisko, int matematyka, int polski, int angielski)
        {
            this.imie = imie;
            this.nazwisko = nazwisko;
            this.matematyka = matematyka;
            this.polski = polski;
            this.angielski = angielski;
        }

        public double ObliczSrednia()
        {
            double srednia = (matematyka + polski + angielski) / 3.0;
            return Math.Round(srednia, 2);
        }

        public bool CzyZagrozony()
        {
            return matematyka == 1 || polski == 1 || angielski == 1;
        }

        /**********************************************
        nazwa metody: WyswietlDane
        opis metody: Wyswietla w konsoli imie, nazwisko oraz srednia ocen ucznia zaokraglona do dwoch miejsc po przecinku.
        parametry: brak
        zwracany typ i opis: void - metoda nie zwraca zadnej wartosci
        autor: Kacper Dondzik
        ***********************************************/
        public void WyswietlDane()
        {
            var kulturaPl = new CultureInfo("pl-PL");
            Console.WriteLine($"{imie} {nazwisko} | Średnia: {ObliczSrednia().ToString("F2", kulturaPl)}");
        }
    }
}

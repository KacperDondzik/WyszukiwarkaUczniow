using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;

namespace WyszukiwarkaUczniow
{
    public class Klasa
    {
        private List<Uczen> uczniowie = new List<Uczen>();

        public Klasa(string sciezkaPliku)
        {
            if (!File.Exists(sciezkaPliku))
            {
                throw new FileNotFoundException($"Nie znaleziono pliku: {sciezkaPliku}");
            }

            WczytajZPliku(sciezkaPliku);
        }

        private void WczytajZPliku(string sciezkaPliku)
        {
            uczniowie.Clear();
            foreach (string linia in File.ReadAllLines(sciezkaPliku))
            {
                if (string.IsNullOrWhiteSpace(linia))
                    continue;

                string[] czesci = linia.Split(new[] { ';', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (czesci.Length >= 5 &&
                    int.TryParse(czesci[2].Trim(), out int mat) &&
                    int.TryParse(czesci[3].Trim(), out int pol) &&
                    int.TryParse(czesci[4].Trim(), out int ang))
                {
                    uczniowie.Add(new Uczen(czesci[0].Trim(), czesci[1].Trim(), mat, pol, ang));
                }
            }
        }

        public List<Uczen> PobierzZagrozonych()
        {
            return uczniowie.Where(u => u.CzyZagrozony()).ToList();
        }

        public void WyswietlWszystkich()
        {
            foreach (Uczen uczen in uczniowie)
            {
                uczen.WyswietlDane();
            }
        }

        public List<Uczen> WyszukajPoNazwisku(string prefiks)
        {
            if (string.IsNullOrWhiteSpace(prefiks))
            {
                return new List<Uczen>(uczniowie);
            }

            return uczniowie
                .Where(u => u.Nazwisko.StartsWith(prefiks.Trim(), StringComparison.CurrentCultureIgnoreCase))
                .ToList();
        }
    }
}

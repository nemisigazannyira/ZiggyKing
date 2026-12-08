using System.IO;
using System;

namespace Ziggatron
{
    class Sorozat
    {
        public string Nev { get; set; }
        public int EpizodPerc { get; set; }
        public int IntroPerc { get; set; }
    }
    class Program
    {
        static string Kerdez(string kerdes)
        {
            Console.WriteLine(kerdes);
            Console.Write("BEÍROD ");
            return Console.ReadLine();
        }
        static List<Sorozat> Mintak(List<Sorozat> SorozatLista)
        {
            SorozatLista.Add(new Sorozat { Nev = "Papírváros", EpizodPerc = 24, IntroPerc = 2 });
            SorozatLista.Add(new Sorozat { Nev = "Égi posta", EpizodPerc = 22, IntroPerc = 1 });
            SorozatLista.Add(new Sorozat { Nev = "Hetedik Kirk", EpizodPerc = 25, IntroPerc = 3 });
            return SorozatLista;
        }
        static void Main(string[] args)
        {
            List<Sorozat> SorozatLista = new List<Sorozat>();
            SorozatLista = Mintak(SorozatLista);
            bool leave = false;
            while (!leave)
            {
                string Valasz = Kerdez("GÉP 1 – Én választok 2 – Sorsolj 3 – Új elem 0 – Kilépés");
                
                switch (Valasz)
                {
                    case"1":
                        string kerdes="";
                        foreach(Sorozat sorozat in SorozatLista)
                        {
                            kerdes+=sorozat.Nev+", ";
                        };
                        Console.WriteLine($"GÉP {kerdes}");
                        string ValasztotSorozatString= Kerdez("GÉP Melyiket választod? Írd be a nevét!");
                        Sorozat  ValasztotSorozat=null;
                        foreach(Sorozat sorozat in SorozatLista)
                        {
                            if (sorozat.Nev==ValasztotSorozatString)
                            {
                                ValasztotSorozat=sorozat;
                                break;
                            }
                        };
                        int Epizodok=int.Parse(Kerdez("GÉP Hány epizódot néztek meg? (1–24)"));
                        Console.WriteLine($" A klubnak {Epizodok*(ValasztotSorozat.EpizodPerc + ValasztotSorozat.IntroPerc)} percre kell a terem.");
                        return;
                    case"2":
                        Random rnd = new Random ();
                        Sorozat sorsolotSorozat = SorozatLista[rnd.Next(1, SorozatLista.Count)];
                        Console.WriteLine($"GÉP Sorsolva: {sorsolotSorozat.Nev}");
                        int Epizodok2=int.Parse(Kerdez("GÉP Hány epizódot néztek meg? (1–24)"));
                        Console.WriteLine($" A klubnak {Epizodok2*(sorsolotSorozat.EpizodPerc + sorsolotSorozat.IntroPerc)} percre kell a terem.");
                        return;
                    case "3":
                        string ujSorozatNev = Kerdez("GÉP Új sorozat neve: ");
                        int ujSorozatEpizodPerc = int.Parse(Kerdez("GÉP Új sorozat epizodjainak hossza: "));
                        int ujSorozatIntroPerc = int.Parse(Kerdez("GÉP Új sorozat intro zenejenek hossza: "));
                        SorozatLista.Add(new Sorozat {Nev = ujSorozatNev, EpizodPerc = ujSorozatEpizodPerc, IntroPerc = ujSorozatIntroPerc});
                        Console.WriteLine("GÉP Uj sorozat felveve");
                        return;
                    case "0":
                        leave = true;
                        return;
                }
            }

        }
    }
}
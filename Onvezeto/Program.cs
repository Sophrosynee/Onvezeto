using System.Text;

namespace Onvezeto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var autok = new List<Auto>();
            //vagy: List<Auto> autok = new List<Auto>();
            //vagy: List<Auto> autok = [];

            foreach (var sor in File.ReadAllLines(@"..\..\..\src\autok.txt").Skip(1))
            {
                 autok.Add(new Auto(sor));
            }

            foreach (var item in autok)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n7. feladat");

            List<Auto> felautomatikus = [];
            foreach (var item in autok)
            {
                if (item.SAESzint == "félautomatikus" && item.VezetesiMod == "manuális")
                {
                    felautomatikus.Add(item);
                }
            }

            if (felautomatikus.Count == 0)
            {
                Console.WriteLine("Nincs ilyen autó");
            }
            else
            {
                Console.WriteLine($"{felautomatikus.Count} ilyen autó van.");
            }

            Console.WriteLine("\n8. feladat");

            var max = autok.Max(x => x.VezetoiBeavatkozasok);

            Console.WriteLine("Legkevésbé önálló autók:");

            int db = 0;
            foreach (var item in autok)
            {
                if (item.VezetoiBeavatkozasok == max)
                {
                    Console.WriteLine(item);
                    db++;
                }
            }
            if (db == 0)
            {
                Console.WriteLine("Hiba! Nincs ilyen autó.");
            }
            else
            {
                Console.WriteLine($"{db} ilyen van.");
                Console.WriteLine($"Max érték: {max}");
            }
           

            Console.WriteLine("\n9. feladat");

            Console.WriteLine($"A legkisebb szélességi koordináta: {autok.Min(x => x.KoordinataSzelesseg)}");

            Console.WriteLine("\n10. feladat");
            var gyartok = new List<string>();
            foreach (var item in autok)
            {
                if (item.VezetesiMod == "automatikus")
                {
                    gyartok.Add(item.GyartoEsModell.Split(" ")[0]);
                }
            }
            gyartok.Sort();
            var egyediGyartok = gyartok.Distinct().ToList();

            if (egyediGyartok.Count == 0)
            {
                Console.WriteLine("Nincs ilyen autó!");
            }
            else
            {
                Console.WriteLine("Gyártók:");
                foreach (var item in egyediGyartok)
                {
                    Console.WriteLine(item);
                }
            }

            Console.WriteLine("\n11. feladat");


            for (int i = 0; i < autok.Count; i++)
            {
                if (autok[i].AktualisSebesseg > 85 && autok[i].AktualisSebesseg < 95 && autok[i].Szenzorok
            .Split(",").Length >= 3)
                {
                    Console.Write($"{i + 1} ");
                }
            }

            Console.WriteLine("\n12. feladat");

            using var sw = new StreamWriter(@"..\..\..\src\nagybetusek.txt");

            foreach (var item in autok)
            {
                sw.WriteLine($"{item.Atalakito()}, {item.SAESzint}");
            }

            Console.ReadLine();
        }      
    }
}

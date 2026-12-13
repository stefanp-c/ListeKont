using System;
using System.Collections.Generic;
using System.Linq;

namespace KosarkasiLista // Proveri svoj namespace
{
    public class Kosarkas
    {
        // ... postojeći atributi, konstruktori i ZaFajl() ostaju isti ...

        // 1. Statička metoda: Broj košarkaša po pozicijama
        public static Dictionary<string, int> BrojKosarkasaPoPoziciji(List<Kosarkas> lista)
        {
            Dictionary<string, int> rezultat = new Dictionary<string, int>
            {
                { "Bek", 0 },
                { "Krilo", 0 },
                { "Centar", 0 },
                { "Plejmejker", 0 }
            };

            foreach (Kosarkas k in lista)
            {
                if (rezultat.ContainsKey(k.Pozicija))
                {
                    rezultat[k.Pozicija]++;
                }
                else
                {
                    rezultat[k.Pozicija] = 1;
                }
            }

            return rezultat;
        }

        // 2. Statička metoda: Odabrani broj najefikasnijih košarkaša
        public static List<Kosarkas> Najefikasniji(List<Kosarkas> lista, int broj)
        {
            return lista
                .OrderByDescending(k => k.ProsecniPoeni)
                .Take(broj)
                .ToList();
        }
    }
}

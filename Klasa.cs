using System;

namespace KosarkasiLista // NAPOMENA: Proveri da li se namespace poklapa sa tvojim projektom (pogledaj u Form1.cs)
{
    public class Kosarkas
    {
        public int Id { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public string Klub { get; set; }
        public string Pozicija { get; set; }
        public double Visina { get; set; }
        public double ProsecniPoeni { get; set; }

        public Kosarkas() { }

        public Kosarkas(int id, string prezime, DateTime datumRodjenja, string klub, string pozicija, double visina, double prosecniPoeni)
        {
            Id = id;
            Prezime = prezime;
            DatumRodjenja = datumRodjenja;
            Klub = klub;
            Pozicija = pozicija;
            Visina = visina;
            ProsecniPoeni = prosecniPoeni;
        }

        // Format za upis u fajl (odvojeno tačka-zarezom radi lakšeg učitavanja)
        public string ZaFajl()
        {
            return $"{Id};{Prezime};{DatumRodjenja:yyyy-MM-dd};{Klub};{Pozicija};{Visina};{ProsecniPoeni}";
        }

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

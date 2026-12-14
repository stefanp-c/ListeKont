================================================================================
1. KLASA: Automobil.cs
================================================================================
using System;
using System.Collections.Generic;
using System.Linq;

namespace AutomobiliApp // NAPOMENA: Proveri da li se namespace poklapa sa tvojim projektom
{
    public class Automobil
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public string Proizvodjac { get; set; } // bmw, zastava, fiat, mercedes
        public DateTime DatumProizvodnje { get; set; }
        public int BrojAutomobila { get; set; }
        public string Boja { get; set; }
        public double Cena { get; set; }

        public Automobil() { }

        public Automobil(int id, string model, string proizvodjac, DateTime datumProizvodnje, int brojAutomobila, string boja, double cena)
        {
            Id = id;
            Model = model;
            Proizvodjac = proizvodjac;
            DatumProizvodnje = datumProizvodnje;
            BrojAutomobila = brojAutomobila;
            Boja = boja;
            Cena = cena;
        }

        // Formatiran ispis sa fiksnom širinom karaktera za tabelarni prikaz u ListBox-u
        public override string ToString()
        {
            return $"{Id,-5}{Proizvodjac,-12}{Model,-15}{DatumProizvodnje,-13:dd.MM.yyyy.}{BrojAutomobila,-6}{Boja,-12}{Cena,10:0.00}";
        }

        // Format za upis u fajl (odvojeno separatorom '|' kako zadatak zahteva)
        public string ZaFajl()
        {
            return $"{Id}|{Model}|{Proizvodjac}|{DatumProizvodnje:dd.MM.yyyy.}|{BrojAutomobila}|{Boja}|{Cena}";
        }

        // 1. Statička metoda: Ukupan broj automobila po proizvođaču
        public static Dictionary<string, int> BrojAutomobilaPoProizvodjacu(List<Automobil> lista)
        {
            Dictionary<string, int> rezultat = new Dictionary<string, int>
            {
                { "bmw", 0 },
                { "zastava", 0 },
                { "fiat", 0 },
                { "mercedes", 0 }
            };

            foreach (Automobil a in lista)
            {
                string kljuc = a.Proizvodjac.ToLower();
                if (rezultat.ContainsKey(kljuc))
                {
                    rezultat[kljuc] += a.BrojAutomobila;
                }
                else
                {
                    rezultat[kljuc] = a.BrojAutomobila;
                }
            }

            return rezultat;
        }

        // 2. Statička metoda: Odabrani broj najskupljih automobila
        public static List<Automobil> NajskupljiAutomobili(List<Automobil> lista, int broj)
        {
            return lista
                .OrderByDescending(a => a.Cena)
                .Take(broj)
                .ToList();
        }
    }
}


================================================================================
2. PRVI PROZOR: Form1.cs
================================================================================
/*
   NAPOMENA ZA DIZAJNER (Form1):
   - Kontrole za unos: tbModel (TextBox), cmbProizvodjac (ComboBox), monthCalendar1 (MonthCalendar),
     tbBrojAutomobila (TextBox), tbBoja (TextBox), tbCena (TextBox)
   - Kontrole za prikaz: lblZaglavlje (Label - opciono iznad listBox-a), listBox1 (ListBox)
   - Za listBox1 u Properties postaviti SelectionMode = MultiExtended (da bi radilo brisanje više selektovanih)
   - Dugmad i opcije: btnUnesi, btnIzmeni, btnObrisi, rbSelektovani, rbSvi, btnUcitaj, btnSacuvaj
   - Panel sa labelom: lblStatistika (Label unutar Panel-a, povezan događaj Click)
   - Dijalozi: openFileDialog1, saveFileDialog1
*/

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace AutomobiliApp // NAPOMENA: Proveri da li se namespace poklapa sa tvojim projektom
{
    public partial class Form1 : Form
    {
        List<Automobil> automobili = new List<Automobil>();
        int sledeciId = 1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Postavljanje monospace fonta (Consolas) da bi kolone u ListBox-u bile savršeno poravnate
            listBox1.Font = new Font("Consolas", 10);

            // Ako si dodao labelu lblZaglavlje iznad listBox1, ovo će poravnati nazive kolona
            if (lblZaglavlje != null)
            {
                lblZaglavlje.Font = new Font("Consolas", 10, FontStyle.Bold);
                lblZaglavlje.Text = $"{"ID",-5}{"Proizvođač",-12}{"Model",-15}{"Datum",-13}{"Kom.",-6}{"Boja",-12}{"Cena",10}";
            }

            if (cmbProizvodjac.Items.Count == 0)
            {
                cmbProizvodjac.Items.AddRange(new string[] { "bmw", "zastava", "fiat", "mercedes" });
            }
            cmbProizvodjac.SelectedIndex = 0;
            rbSelektovani.Checked = true;
        }

        // Pomoćna metoda za osvežavanje ListBox-a
        private void OsveziPrikaz()
        {
            listBox1.Items.Clear();
            foreach (Automobil a in automobili)
            {
                listBox1.Items.Add(a);
            }
        }

        // Pomoćna metoda za čišćenje kontrola nakon unosa/izmene/brisanja
        private void OcistiKontrole()
        {
            tbModel.Clear();
            tbBoja.Clear();
            tbCena.Clear();
            tbBrojAutomobila.Clear();
            monthCalendar1.SetDate(DateTime.Today);
            if (cmbProizvodjac.Items.Count > 0)
                cmbProizvodjac.SelectedIndex = 0;
        }

        // Pomoćna metoda za validaciju unosa (baca izuzetke ako format nije ispravan)
        private void ValidirajUnos(out string model, out string proizvodjac, out DateTime datum, out int brojKomada, out string boja, out double cena)
        {
            model = tbModel.Text.Trim();
            boja = tbBoja.Text.Trim();

            if (string.IsNullOrWhiteSpace(model))
                throw new Exception("Morate uneti model automobila.");

            if (cmbProizvodjac.SelectedItem == null)
                throw new Exception("Morate izabrati proizvođača.");
            proizvodjac = cmbProizvodjac.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(boja))
                throw new Exception("Morate uneti boju automobila.");

            datum = monthCalendar1.SelectionStart.Date;
            if (datum > DateTime.Today)
                throw new Exception("Datum proizvodnje ne može biti u budućnosti!");

            if (!int.TryParse(tbBrojAutomobila.Text.Trim(), out brojKomada) || brojKomada <= 0)
                throw new FormatException("Broj automobila mora biti ceo pozitivan broj.");

            if (!double.TryParse(tbCena.Text.Trim(), out cena) || cena <= 0)
                throw new FormatException("Cena mora biti pozitivan broj.");
        }

        // 1. DUGME UNESI
        private void btnUnesi_Click(object sender, EventArgs e)
        {
            try
            {
                ValidirajUnos(out string model, out string proizvodjac, out DateTime datum, out int brojKomada, out string boja, out double cena);

                Automobil novi = new Automobil(sledeciId, model, proizvodjac, datum, brojKomada, boja, cena);
                sledeciId++; // Automatsko uvećanje ID-a

                automobili.Add(novi);
                OsveziPrikaz();
                OcistiKontrole();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška pri unosu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 2. UČITAVANJE PODATAKA U KONTROLE KADA SE SELEKTUJE RED U LISTBOX-U
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItems.Count == 1)
            {
                Automobil izabrani = (Automobil)listBox1.SelectedItem;
                if (izabrani != null)
                {
                    tbModel.Text = izabrani.Model;
                    cmbProizvodjac.SelectedItem = izabrani.Proizvodjac;
                    monthCalendar1.SetDate(izabrani.DatumProizvodnje);
                    tbBrojAutomobila.Text = izabrani.BrojAutomobila.ToString();
                    tbBoja.Text = izabrani.Boja;
                    tbCena.Text = izabrani.Cena.ToString();
                }
            }
        }

        // 3. DUGME IZMENI
        private void btnIzmeni_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItems.Count != 1)
            {
                MessageBox.Show("Za izmenu mora biti selektovan tačno jedan automobil!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                ValidirajUnos(out string model, out string proizvodjac, out DateTime datum, out int brojKomada, out string boja, out double cena);

                Automobil izabrani = (Automobil)listBox1.SelectedItem;
                izabrani.Model = model;
                izabrani.Proizvodjac = proizvodjac;
                izabrani.DatumProizvodnje = datum;
                izabrani.BrojAutomobila = brojKomada;
                izabrani.Boja = boja;
                izabrani.Cena = cena;

                OsveziPrikaz();
                OcistiKontrole();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška pri izmeni", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 4. DUGME OBRIŠI
        private void btnObrisi_Click(object sender, EventArgs e)
        {
            if (rbSvi.Checked)
            {
                automobili.Clear();
                OsveziPrikaz();
                OcistiKontrole();
            }
            else if (rbSelektovani.Checked)
            {
                if (listBox1.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Nijedan automobil nije selektovan za brisanje!", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                List<Automobil> zaBrisanje = new List<Automobil>();
                foreach (Automobil a in listBox1.SelectedItems)
                {
                    zaBrisanje.Add(a);
                }

                foreach (Automobil a in zaBrisanje)
                {
                    automobili.Remove(a);
                }

                OsveziPrikaz();
                OcistiKontrole();
            }
        }

        // 5. DUGME UČITAJ IZ FAJLA (nadodaje na postojeću listu, separator '|')
        private void btnUcitaj_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Tekstualni fajlovi (*.txt)|*.txt|Svi fajlovi (*.*)|*.*";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] linije = File.ReadAllLines(openFileDialog1.FileName);
                    foreach (string linija in linije)
                    {
                        if (string.IsNullOrWhiteSpace(linija)) continue;

                        string[] delovi = linija.Split('|');
                        // Očekujemo format: Id|Model|Proizvodjac|Datum|BrojAutomobila|Boja|Cena
                        int ucitaniId = int.Parse(delovi[0]);
                        string model = delovi[1];
                        string proizvodjac = delovi[2];
                        DateTime datum = DateTime.ParseExact(delovi[3], "dd.MM.yyyy.", CultureInfo.InvariantCulture);
                        int brojKomada = int.Parse(delovi[4]);
                        string boja = delovi[5];
                        double cena = double.Parse(delovi[6]);

                        if (ucitaniId >= sledeciId)
                        {
                            sledeciId = ucitaniId + 1;
                        }

                        automobili.Add(new Automobil(ucitaniId, model, proizvodjac, datum, brojKomada, boja, cena));
                    }

                    OsveziPrikaz();
                    MessageBox.Show("Podaci su uspešno učitani!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri čitanju fajla (proverite format): " + ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 6. DUGME SAČUVAJ U FAJL
        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Tekstualni fajlovi (*.txt)|*.txt|Svi fajlovi (*.*)|*.*";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog1.FileName))
                    {
                        foreach (Automobil a in automobili)
                        {
                            sw.WriteLine(a.ZaFajl());
                        }
                    }
                    MessageBox.Show("Podaci su uspešno sačuvani!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Greška pri čuvanju fajla: " + ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 7. KLIK NA LABELU STATISTIKA U PANELU OTVARA DRUGI PROZOR
        private void lblStatistika_Click(object sender, EventArgs e)
        {
            FormStatistika formaStat = new FormStatistika(automobili);
            formaStat.ShowDialog();
        }
    }
}


================================================================================
3. DRUGI PROZOR: FormStatistika.cs
================================================================================
/*
   NAPOMENA ZA DIZAJNER (FormStatistika):
   - Kontrole: rbPoProizvodjacu (RadioButton), rbNajskuplji (RadioButton),
     numUpDown (NumericUpDown - Minimum postaviti na 1), btnPrikazi (Button), chart1 (Chart)
*/

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AutomobiliApp // NAPOMENA: Proveri da li se namespace poklapa sa tvojim projektom
{
    public partial class FormStatistika : Form
    {
        private List<Automobil> listaAutomobila;

        public FormStatistika(List<Automobil> automobili)
        {
            InitializeComponent();
            listaAutomobila = automobili;
        }

        private void FormStatistika_Load(object sender, EventArgs e)
        {
            rbPoProizvodjacu.Checked = true;
        }

        private void btnPrikazi_Click(object sender, EventArgs e)
        {
            if (listaAutomobila == null || listaAutomobila.Count == 0)
            {
                MessageBox.Show("Lista automobila je prazna! Unesite ili učitajte podatke prvo.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            chart1.Series.Clear();
            chart1.Titles.Clear();

            Series serija = new Series();
            serija.ChartType = SeriesChartType.Line; // Linearni grafikon
            serija.BorderWidth = 3;
            serija.MarkerStyle = MarkerStyle.Circle;
            serija.MarkerSize = 8;
            serija.IsValueShownAsLabel = true;

            if (rbPoProizvodjacu.Checked)
            {
                chart1.Titles.Add("Ukupan broj automobila po proizvođaču");
                serija.Name = "Broj automobila";

                Dictionary<string, int> poProizvodjacu = Automobil.BrojAutomobilaPoProizvodjacu(listaAutomobila);

                foreach (var par in poProizvodjacu)
                {
                    serija.Points.AddXY(par.Key, par.Value);
                }
            }
            else if (rbNajskuplji.Checked)
            {
                int broj = (int)numUpDown.Value;
                chart1.Titles.Add($"Top {broj} najskupljih automobila");
                serija.Name = "Cena (€)";

                List<Automobil> najskuplji = Automobil.NajskupljiAutomobili(listaAutomobila, broj);

                foreach (Automobil a in najskuplji)
                {
                    // Dodajemo ID uz model da se tačke ne bi spojile ako dva automobila imaju isti naziv modela
                    serija.Points.AddXY($"{a.Model} (ID:{a.Id})", a.Cena);
                }
            }

            chart1.Series.Add(serija);
        }
    }
}

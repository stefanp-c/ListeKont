private void btnPrikazi_Click(object sender, EventArgs e)
{
    if (kosarkasi.Count == 0)
    {
        MessageBox.Show("Lista košarkaša je prazna! Unesite ili učitajte podatke prvo.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return;
    }

    // Resetujemo prethodni sadržaj grafikona
    chart1.Series.Clear();
    chart1.Titles.Clear();

    Series serija = new Series();
    serija.ChartType = SeriesChartType.Column; // Stubičasti grafikon (Column)
    serija.IsValueShownAsLabel = true; // Prikazuje tačan broj iznad svakog stubića

    if (rbBrojKosarkasaPoPoziciji.Checked)
    {
        chart1.Titles.Add("Broj košarkaša po pozicijama");
        serija.Name = "Broj košarkaša";

        Dictionary<string, int> poPozicijama = Kosarkas.BrojKosarkasaPoPoziciji(kosarkasi);

        foreach (var par in poPozicijama)
        {
            serija.Points.AddXY(par.Key, par.Value);
        }
    }
    else if (rbNajefikasniji.Checked)
    {
        int broj = (int)numUpDown.Value;
        chart1.Titles.Add($"Top {broj} najefikasnijih košarkaša");
        serija.Name = "Prosečan broj poena";

        List<Kosarkas> topKosarkasi = Kosarkas.Najefikasniji(kosarkasi, broj);

        foreach (Kosarkas k in topKosarkasi)
        {
            // Dodajemo ID uz prezime da se stubići ne bi spojili ako dva igrača imaju isto prezime
            serija.Points.AddXY($"{k.Prezime} (ID:{k.Id})", k.ProsecniPoeni);
        }
    }

    chart1.Series.Add(serija);
}

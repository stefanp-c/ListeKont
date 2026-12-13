private void Form1_Load(object sender, EventArgs e)
{
    dtpDatumRodjenja.Format = DateTimePickerFormat.Custom;
    dtpDatumRodjenja.CustomFormat = "dd.MM.yyyy.";

    // ... ostatak postojećeg koda u Form1_Load
}
private void OsveziPrikaz()
{
    dataGridView.DataSource = null;
    dataGridView.DataSource = kosarkasi;

    if (dataGridView.Columns["DatumRodjenja"] != null)
    {
        dataGridView.Columns["DatumRodjenja"].DefaultCellStyle.Format = "dd.MM.yyyy.";
    }

    dataGridView.ClearSelection();
}
public string ZaFajl()
{
    return $"{Id};{Prezime};{DatumRodjenja:dd.MM.yyyy.};{Klub};{Pozicija};{Visina};{ProsecniPoeni}";
}
DateTime datum = DateTime.ParseExact(delovi[2], "dd.MM.yyyy.", CultureInfo.InvariantCulture);

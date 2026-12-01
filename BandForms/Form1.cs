using BandForms.BookModels;

namespace BandForms
{
    public partial class Form1 : Form
    {
        FunnyDatabaseContext context = new FunnyDatabaseContext();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FilterBands();
        }

        void FilterBands()
        {
            var szurt = (from x in context.Bands
                         where x.Name.Contains(textBoxNameFilter.Text)
                         && x.Genre.Contains(textBoxGenreFilter.Text)
                         select x).ToList();

            bandBindingSource.DataSource = szurt;

            var osszesito = (from x in szurt
                             select new BandSummary
                             {
                                 Azonosito = x.BandId,
                                 Zenekar = x.Name,
                                 Mufaj = x.Genre,
                                 Orszag = x.Country,
                                 AlakulasEve = x.FormationYear,
                                 Statusz = x.IsActive ? "Aktív" : "Feloszlott"
                             }).ToList();

            bandSummaryBindingSource.DataSource = osszesito;
        }

        private void textBoxNameFilter_TextChanged(object sender, EventArgs e)
        {
            FilterBands();
        }

        private void textBoxGenreFilter_TextChanged(object sender, EventArgs e)
        {
            FilterBands();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                bandBindingSource.EndEdit();
                context.SaveChanges();
                FilterBands();
                MessageBox.Show("Módosítások mentve!");
            }
            catch (Exception ex)
            {

                MessageBox.Show("Hiba mentéskor: " + ex.Message);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddBand fab = new FormAddBand();
            if (fab.ShowDialog() == DialogResult.OK)
            {
                context.Bands.Add(fab.NewBand);
                try
                {
                    context.SaveChanges();
                    FilterBands();
                    MessageBox.Show("Új zenekar sikeresen rögzítve!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba: " + ex.Message);
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            var currentBand = bandBindingSource.Current as Band;
            if (currentBand == null) return;

            if (MessageBox.Show($"Biztosan törlöd a(z) {currentBand.Name} zenekart?",
                "Törlés megerősítése", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                context.Bands.Remove(currentBand);
                context.SaveChanges();
                FilterBands();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba törléskor: " + ex.Message);
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Biztosan ki szeretnél lépni?", "Kilépés",
                MessageBoxButtons.YesNo) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}

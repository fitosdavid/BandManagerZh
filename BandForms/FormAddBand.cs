using BandForms.BookModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BandForms
{
    public partial class FormAddBand : Form
    {
        public Band NewBand = new Band();
        public FormAddBand()
        {
            InitializeComponent();
        }

        private void FormAddBand_Load(object sender, EventArgs e)
        {
            Check();
        }

        void Check()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                textBoxName.BackColor = Color.Salmon;
                errorProvider1.SetError(textBoxName, "A zenekar neve nem lehet üres!");
                isValid = false;
            }
            else
            {
                textBoxName.BackColor = Color.LightGreen;
                errorProvider1.SetError(textBoxName, "");
            }

            if (string.IsNullOrWhiteSpace(textBoxGenre.Text))
            {
                textBoxGenre.BackColor = Color.Salmon;
                errorProvider1.SetError(textBoxGenre, "A műfaj megadása kötelező!");
                isValid = false;
            }
            else
            {
                textBoxGenre.BackColor = Color.LightGreen;
                errorProvider1.SetError(textBoxGenre, "");
            }

            if (string.IsNullOrWhiteSpace(textBoxCountry.Text))
            {
                textBoxCountry.BackColor = Color.Salmon;
                errorProvider1.SetError(textBoxCountry, "Az ország megadása kötelező!");
                isValid = false;
            }
            else
            {
                textBoxCountry.BackColor = Color.LightGreen;
                errorProvider1.SetError(textBoxCountry, "");
            }

            if (!int.TryParse(textBoxYear.Text, out int year) || year < 1900 || year > DateTime.Now.Year)
            {
                textBoxYear.BackColor = Color.Salmon;
                errorProvider1.SetError(textBoxYear, "Érvényes évszám kell (1900 - jelen)!");
                isValid = false;
            }
            else
            {
                textBoxYear.BackColor = Color.LightGreen;
                errorProvider1.SetError(textBoxYear, "");
            }

            buttonOk.Enabled = isValid;

        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {
            Check();
        }

        private void textBoxGenre_TextChanged(object sender, EventArgs e)
        {
            Check();
        }

        private void textBoxCountry_TextChanged(object sender, EventArgs e)
        {
            Check();
        }

        private void textBoxYear_TextChanged(object sender, EventArgs e)
        {
            Check();
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            NewBand.Name = textBoxName.Text.Trim();
            NewBand.Genre = textBoxGenre.Text.Trim();
            NewBand.Country = textBoxCountry.Text.Trim();
            NewBand.FormationYear = int.Parse(textBoxYear.Text);
            NewBand.IsActive = checkBoxActive.Checked;
        }
    }
}

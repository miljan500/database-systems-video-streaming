using SBP_VideoStreaming.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SBP_VideoStreaming.Forme.Sadrzaji
{
    public partial class DodajSadrzaj : Form
    {
        public DodajSadrzaj()
        {
            InitializeComponent();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (!ValidirajPolja())
                return;

            bool uspesno = false;
            string poruka = "";

            if (rbFilm.Checked)
            {
                uspesno = DTOManager.SacuvajFilm(KreirajFilmIzForme());
                poruka = "Film je uspešno dodat!";
            }
            else if (rbSerija.Checked)
            {
                uspesno = DTOManager.SacuvajSeriju(KreirajSerijuIzForme());
                poruka = "Serija je uspešno dodata!";
            }
            else if (rbPrenosUzivo.Checked)
            {
                uspesno = DTOManager.SacuvajPrenosUzivo(KreirajPrenosUzivoIzForme());
                poruka = "Prenos uživo je uspešno dodat!";
            }

            if (uspesno)
            {
                MessageBox.Show(poruka, "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
        private FilmBasic KreirajFilmIzForme()
        {
            return new FilmBasic
            {
                Naslov = tb1.Text.Trim(),
                Opis = tb2.Text.Trim(),
                Originalni_naslov = tb3.Text.Trim(),
                Godina_produkcije = (int)num1.Value,
                Originalni_jezik = tb4.Text.Trim(),
                Zemlja_porekla = tb5.Text.Trim(),
                Uzrastna_oznaka = cbUzrast.SelectedItem?.ToString().Trim().Replace(" ", "_") ?? string.Empty,
                Status_objave = cbStatusObjave.SelectedItem?.ToString().Trim().Replace(" ", "_") ?? string.Empty,
                Reziser = tb6.Text.Trim(),
                Scenarista = tb7.Text.Trim(),
                Trajanje = (int)num2.Value,
                Zanrovi = new List<string>(),
                Nagrade = new List<string>()
            };
        }

        private SerijaBasic KreirajSerijuIzForme()
        {
            var serijaDto = new SerijaBasic
            {
                Naslov = tb1.Text.Trim(),
                Opis = tb2.Text.Trim(),
                Originalni_naslov = tb3.Text.Trim(),
                Godina_produkcije = (int)num1.Value,
                Originalni_jezik = tb4.Text.Trim(),
                Zemlja_porekla = tb5.Text.Trim(),
                Uzrastna_oznaka = cbUzrast.SelectedItem?.ToString().Trim().Replace(" ", "_") ?? string.Empty,
                Status_objave = cbStatusObjave.SelectedItem?.ToString().Trim().Replace(" ", "_") ?? string.Empty
            };

            var prvaSezona = new SezonaBasic
            {
                Redni_broj_sezone = 1,
                Naslov = tb9.Text.Trim(),
                Datum_objave = date2.Value,
                Datum_zavrsetka = date3.Value,
                Opis = tb10.Text.Trim(),
            };

            serijaDto.Sezone.Add(prvaSezona);

            return serijaDto;
        }

        private PrenosUzivoBasic KreirajPrenosUzivoIzForme()
        {
            return new PrenosUzivoBasic
            {
                Naslov = tb1.Text.Trim(),
                Opis = tb2.Text.Trim(),
                Originalni_naslov = tb3.Text.Trim(),
                Godina_produkcije = (int)num1.Value,
                Originalni_jezik = tb4.Text.Trim(),
                Zemlja_porekla = tb5.Text.Trim(),
                Uzrastna_oznaka = cbUzrast.SelectedItem?.ToString().Trim().Replace(" ", "_") ?? string.Empty,
                Status_objave = cbStatusObjave.SelectedItem?.ToString().Trim().Replace(" ", "_") ?? string.Empty,
                Vreme_pocetka = date1.Value,
                Kanal_emitovanja = tb8.Text.Trim(),
                Status_prenosa = cbStatusPrenosa.SelectedItem?.ToString().Trim().Replace(" ", "_") ?? string.Empty,
                Dostupnost_naknadnog_gledanja = checkBox1.Checked
            };
        }

        private void DodajSadrzaj_Load(object sender, EventArgs e)
        {
            cbUzrast.SelectedIndex = 0;
            cbStatusObjave.SelectedIndex = 0;
            cbStatusPrenosa.SelectedIndex = 0;

            this.Height -= 400;

            panelFilm.Visible = true;
            panelPrenos.Visible = false;
            panelSerija.Visible = false;
            Point panelTopLeft = new Point(40, 402);
            Point panelTopLeftSerija = new Point(40, 387);
            panelPrenos.Location = panelTopLeft;
            panelFilm.Location = panelTopLeft;
            panelSerija.Location = panelTopLeftSerija;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void radioCheckedChangeMain()
        {
            panelFilm.Visible = rbFilm.Checked;
            panelPrenos.Visible = rbPrenosUzivo.Checked;
            panelSerija.Visible = rbSerija.Checked;
        }

        private void rbFilm_CheckedChanged(object sender, EventArgs e)
        {
            radioCheckedChangeMain();
        }

        private void rbSerija_CheckedChanged(object sender, EventArgs e)
        {
            radioCheckedChangeMain();
        }

        private void rbPrenosUzivo_CheckedChanged(object sender, EventArgs e)
        {
            radioCheckedChangeMain();
        }

        private bool ValidirajPolja()
        {
            if (string.IsNullOrWhiteSpace(tb1.Text))
            {
                MessageBox.Show("Unesite naslov sadržaja.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb1.Focus();
                return false;
            }

            return true;
        }

        private void OcistiPolja(Control parent)
        {
            foreach (Control kontrola in parent.Controls)
            {
                if (kontrola is TextBox tb)
                    tb.Clear();

                else if (kontrola is NumericUpDown num)
                    num.Value = num.Minimum;

                else if (kontrola is DateTimePicker dtp)
                    dtp.Value = DateTime.Today;

                else if (kontrola is ComboBox cb)
                    cb.SelectedIndex = 0;

                else if (kontrola is RichTextBox rtb)
                    rtb.Clear();

                else if (kontrola is Panel panel)
                    OcistiPolja(panel);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OcistiPolja(this);
        }
    }
}

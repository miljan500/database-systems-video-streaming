using SBP_VideoStreaming.Entiteti;
using SBP_VideoStreaming.Forme.Sadrzaji;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SBP_VideoStreaming.Forme
{
    public partial class SadrzajiForma : Form
    {
        public SadrzajiForma()
        {
            InitializeComponent();
            cbTip.SelectedIndex = 0;
        }

        private void SadrzajiForma_Load(object sender, EventArgs e)
        {
            PopuniPodatke();
        }

        private void PopuniPodatke()
        {
            try
            {
                dgv.DataSource = DTOManager.VratiSavSadrzaj();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Greška na formi sadrzaja", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                string naziv = tbNaziv.Text;

                string tip = cbTip.SelectedItem?.ToString()?.Replace(" ", "_") ?? "";

                var filtriranaLista = DTOManager.PretraziSadrzaj(naziv, tip, "SVI");

                dgv.DataSource = filtriranaLista;

                if (filtriranaLista.Count == 0)
                {
                    MessageBox.Show("Nije pronađen nijedan sadržaj sa zadatim parametrima.", "Obaveštenje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri pretrazi: " + ex.Message, "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            DodajSadrzaj dodajForma = new DodajSadrzaj();
            if (dodajForma.ShowDialog() == DialogResult.OK)
                PopuniPodatke();
        }
    }
}

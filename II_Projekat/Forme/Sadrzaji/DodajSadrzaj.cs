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



            cbUzrast.SelectedIndex = 0;
            cbStatusObjave.SelectedIndex = 0;
            cbStatusPrenosa.SelectedIndex = 0;

            this.Height -= 100;

            panelFilm.Visible = true;
            panelPrenos.Visible = false;
            Point panelTopLeft = new Point(56, 402);
            panelPrenos.Location = panelTopLeft;
            panelFilm.Location = panelTopLeft;
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {

        }

        private void DodajSadrzaj_Load(object sender, EventArgs e)
        {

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

        private void button2_Click(object sender, EventArgs e)
        {
            tb1.Text = "";
            tb2.Text = "";
            tb3.Text = "";
            tb4.Text = "";
            tb5.Text = "";
            tb6.Text = "";
            tb7.Text = "";
            tb8.Text = "";

            num1.Value = 2026;
            num2.Value = 20;


        }
    }
}

using NHibernate;
using SBP_VideoStreaming.Entiteti;
using SBP_VideoStreaming.Forme;

namespace SBP_VideoStreaming
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var statistika = DTOManager.VratiPodatkeZaDashboard();

            string sadrzaji =
                $"{statistika.brFilmova} FILMOVA - " +
                $"{statistika.brSerija} SERIJA - " +
                $"{statistika.brPrenosa} PRENOSA UŽIVO";

            label1.Left -= 50;
            label1.Text = sadrzaji;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SadrzajiForma rezervacije = new SadrzajiForma();
            rezervacije.Show();
        }
    }
}

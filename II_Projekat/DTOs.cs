using SBP_VideoStreaming.Entiteti;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace SBP_VideoStreaming.DTOs
{
    #region 0. STATISTIKA

    public class StatistikaSadrzaja
    {
        public int brFilmova { get; set; }
        public int brSerija { get; set; }
        public int brPrenosa { get; set; }
    }

    #endregion

    #region 1. SADRZAJI

    public class SadrzajPregled
    {
        [Browsable(false)]
        public int ID_sadrzaja { get; set; }

        [DisplayName("Naziv")]
        public string Naslov { get; set; }

        [DisplayName("Godina produkcije")]
        public int Godina_produkcije { get; set; }

        [DisplayName("Tip sadržaja")]
        public string TipSadrzaja { get; set; }

        [DisplayName("Zemlja porekla")]
        public string Zemlja_porekla { get; set; }

        [DisplayName("Uzrastna oznaka")]
        public string Uzrastna_oznaka { get; set; }

        [DisplayName("Status objave")]
        public string Status_objave { get; set; }

        public SadrzajPregled() { }

        public SadrzajPregled(Sadrzaj s)
        {
            ID_sadrzaja = s.ID_sadrzaja;
            Naslov = s.Naslov;
            Godina_produkcije = s.Godina_produkcije;
            Zemlja_porekla = s.Zemlja_porekla;
            Uzrastna_oznaka = s.Uzrastna_oznaka;
            Status_objave = s.Status_objave;

            if (s is Film) TipSadrzaja = "FILM";
            else if (s is Serija) TipSadrzaja = "SERIJA";
            else if (s is PrenosUzivo) TipSadrzaja = "PRENOS_UZIVO";
            else TipSadrzaja = "SADRZAJ";
        }
    }

    public class SadrzajBasic
    {
        public int ID_sadrzaja { get; set; }
        public string Naslov { get; set; }
        public string Originalni_naslov { get; set; }
        public string Opis { get; set; }
        public int Godina_produkcije { get; set; }
        public string Originalni_jezik { get; set; }
        public string Zemlja_porekla { get; set; }
        public string Uzrastna_oznaka { get; set; }
        public string Status_objave { get; set; }
        public IList<string> Zanrovi { get; set; }

        public SadrzajBasic()
        {
            Zanrovi = new List<string>();
        }

        public SadrzajBasic(Sadrzaj s)
        {
            ID_sadrzaja = s.ID_sadrzaja;
            Naslov = s.Naslov;
            Originalni_naslov = s.Originalni_naslov;
            Opis = s.Opis;
            Godina_produkcije = s.Godina_produkcije;
            Originalni_jezik = s.Originalni_jezik;
            Zemlja_porekla = s.Zemlja_porekla;
            Uzrastna_oznaka = s.Uzrastna_oznaka;
            Status_objave = s.Status_objave;
            Zanrovi = new List<string>();
            if (s.Zanrovi != null)
            {
                foreach (var z in s.Zanrovi)
                    Zanrovi.Add(z.Zanr_naziv);
            }
        }
    }

    public class FilmBasic : SadrzajBasic
    {
        public string Reziser { get; set; }
        public int Trajanje { get; set; }
        public string Scenarista { get; set; }
        public IList<string> Nagrade { get; set; }

        public FilmBasic() : base()
        {
            Nagrade = new List<string>();
        }

        public FilmBasic(Film f) : base(f)
        {
            Reziser = f.Reziser;
            Trajanje = f.Trajanje;
            Scenarista = f.Scenarista;
            Nagrade = new List<string>();
            if (f.Nagrade != null)
            {
                foreach (var n in f.Nagrade)
                    Nagrade.Add(n.Naziv_nagrade);
            }
        }
    }

    public class SerijaBasic : SadrzajBasic
    {
        public IList<SezonaPregled> Sezone { get; set; }

        public SerijaBasic() : base()
        {
            Sezone = new List<SezonaPregled>();
        }

        public SerijaBasic(Serija s) : base(s)
        {
            Sezone = new List<SezonaPregled>();
            if (s.Sezone != null)
            {
                foreach (var sez in s.Sezone)
                    Sezone.Add(new SezonaPregled(sez));
            }
        }
    }

    public class PrenosUzivoBasic : SadrzajBasic
    {
        public DateTime Vreme_pocetka { get; set; }
        public string Kanal_emitovanja { get; set; }
        public string Status_prenosa { get; set; }
        public bool Dostupnost_naknadnog_gledanja { get; set; }

        public PrenosUzivoBasic() : base() { }

        public PrenosUzivoBasic(PrenosUzivo p) : base(p)
        {
            Vreme_pocetka = p.Vreme_pocetka;
            Kanal_emitovanja = p.Kanal_emitovanja;
            Status_prenosa = p.Status_prenosa;
            Dostupnost_naknadnog_gledanja = p.Dostupnost_naknadnog_gledanja;
        }
    }

    public class SezonaPregled
    {
        public int ID_serije { get; set; }
        public int Redni_broj_sezone { get; set; }
        public string Naslov { get; set; }
        public DateTime Datum_objave { get; set; }
        public DateTime Datum_zavrsetka { get; set; }

        public SezonaPregled() { }

        public SezonaPregled(Sezona s)
        {
            ID_serije = s.ID_serije;
            Redni_broj_sezone = s.Redni_broj_sezone;
            Naslov = s.Naslov;
            Datum_objave = s.Datum_objave;
            Datum_zavrsetka = s.Datum_zavrsetka;
        }
    }

    public class SezonaBasic : SezonaPregled
    {
        public string Opis { get; set; }
        public IList<EpizodaPregled> Epizode { get; set; }

        public SezonaBasic() : base()
        {
            Epizode = new List<EpizodaPregled>();
        }

        public SezonaBasic(Sezona s) : base(s)
        {
            Opis = s.Opis;
            Epizode = new List<EpizodaPregled>();
            if (s.Epizode != null)
            {
                foreach (var e in s.Epizode)
                    Epizode.Add(new EpizodaPregled(e));
            }
        }
    }

    public class EpizodaPregled
    {
        public int ID_serije { get; set; }
        public int Redni_broj_sezone { get; set; }
        public int Redni_broj_epizode { get; set; }
        public string Naslov { get; set; }
        public DateTime Datum_objave { get; set; }
        public int Trajanje { get; set; }

        public EpizodaPregled() { }

        public EpizodaPregled(Epizoda e)
        {
            ID_serije = e.ID_serije;
            Redni_broj_sezone = e.Redni_broj_sezone;
            Redni_broj_epizode = e.Redni_broj_epizode;
            Naslov = e.Naslov;
            Datum_objave = e.Datum_objave;
            Trajanje = e.Trajanje;
        }
    }

    public class EpizodaBasic : EpizodaPregled
    {
        public string Opis { get; set; }

        public EpizodaBasic() : base() { }

        public EpizodaBasic(Epizoda e) : base(e)
        {
            Opis = e.Opis;
        }
    }

    #endregion
}
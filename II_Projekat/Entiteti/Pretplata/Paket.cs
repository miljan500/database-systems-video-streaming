using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Paket
    {
        public virtual int ID_paketa { get; set; }
        public virtual string Naziv { get; set; }
        public virtual decimal Cena { get; set; }
        public virtual string Valuta { get; set; }
        public virtual int Dostupnost_preuzimanja { get; set; }
        public virtual string Tip_paketa { get; set; }
        public virtual int Broj_uredjaja { get; set; }
        public virtual string Rezolucija { get; set; }

        public virtual IList<Nalog> Nalozi { get; set; }
        public virtual IList<IstorijaPretplata> IstorijePretplate { get; set; }
        public virtual IList<RegionPaketa> RegioniVazenja { get; set; }

        public Paket()
        {
            Nalozi = new List<Nalog>();
            IstorijePretplate = new List<IstorijaPretplata>();
            RegioniVazenja = new List<RegionPaketa>();
        }
    }
}

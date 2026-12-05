using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public abstract class Sadrzaj
    {
        public virtual int ID_sadrzaja { get; set; }
        public virtual string Naslov { get; set; }
        public virtual string Originalni_naslov { get; set; }
        public virtual string Opis { get; set; }
        public virtual int Godina_produkcije { get; set; }
        public virtual string Originalni_jezik { get; set; }
        public virtual string Zemlja_porekla { get; set; }
        public virtual string Uzrastna_oznaka { get; set; }
        public virtual string Status_objave { get; set; }

        public virtual Film Film { get; set; }
        public virtual Serija Serija { get; set; }
        public virtual PrenosUzivo PrenosUzivo { get; set; }
        public virtual IList<Gledanje> Gledanja { get; set; }
        public virtual IList<JezickiPodatak> JezickiPodaci { get; set; }
        public virtual IList<Licenciran> Licence { get; set; }
        public virtual IList<SePreporucuje> Preporuke { get; set; }
        public virtual IList<Zanr> Zanrovi { get; set; }

        public Sadrzaj()
        {
            Gledanja = new List<Gledanje>();
            JezickiPodaci = new List<JezickiPodatak>();
            Licence = new List<Licenciran>();
            Preporuke = new List<SePreporucuje>();
            Zanrovi = new List<Zanr>();
        }
    }
}

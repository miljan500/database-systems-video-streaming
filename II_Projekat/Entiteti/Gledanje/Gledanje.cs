using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Gledanje
    {
        public virtual int ID_gledanja { get; set; }
        public virtual string Kvalitet_rezolucije { get; set; }
        public virtual string Tip_uredjaja { get; set; }
        public virtual string Lokacija_pristupa { get; set; }
        public virtual DateTime Vreme_pocetka { get; set; }
        public virtual DateTime Vreme_zavrsetka { get; set; }
        public virtual Sadrzaj Sadrzaj { get; set; }
        public virtual Profil Profil { get; set; }
        public virtual IList<Dogadjaj> Dogadjaji { get; set; }

        public Gledanje()
        {
            Dogadjaji = new List<Dogadjaj>();
        }
    }
}

using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Nalog
    {
        public virtual int ID_naloga { get; set; }
        public virtual string Email { get; set; }
        public virtual DateTime Datum_registracije { get; set; }
        public virtual string Drzava { get; set; }
        public virtual string Nacin_registracije { get; set; }
        public virtual string Status { get; set; }
        public virtual string Jezik { get; set; }
        public virtual string Tip_naloga { get; set; }
        public virtual Paket TrenutniPaket { get; set; }
        public virtual string Tip_placanja { get; set; }

        public virtual IList<IstorijaPretplata> IstorijePretplate { get; set; }
        public virtual IList<Profil> Profili { get; set; }

        public Nalog()
        {
            IstorijePretplate = new List<IstorijaPretplata>();
            Profili = new List<Profil>();
        }
    }
}

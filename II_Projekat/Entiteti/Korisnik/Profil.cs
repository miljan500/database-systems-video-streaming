using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Profil
    {
        public virtual int ID_naloga { get; set; }
        public virtual string Naziv_profila { get; set; }
        public virtual Nalog Nalog { get; set; }
        public virtual string Tip_profila { get; set; }

        public virtual IList<Gledanje> Gledanja { get; set; }
        public virtual IList<SePreporucuje> Preporuke { get; set; }
        public virtual IList<OgranicenjeSadrzaja> OgranicenjaSadrzaja { get; set; }

        public Profil()
        {
            Gledanja = new List<Gledanje>();
            Preporuke = new List<SePreporucuje>();
            OgranicenjaSadrzaja = new List<OgranicenjeSadrzaja>();
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Profil x = (Profil)obj;
            return ID_naloga == x.ID_naloga && Naziv_profila == x.Naziv_profila;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_naloga.GetHashCode();
                if (Naziv_profila != null) hash = hash * 23 + Naziv_profila.GetHashCode();
                return hash;
            }
        }
    }
}

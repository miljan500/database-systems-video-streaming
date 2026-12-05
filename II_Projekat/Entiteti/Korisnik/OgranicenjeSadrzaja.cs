using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class OgranicenjeSadrzaja
    {
        public virtual int ID_naloga { get; set; }
        public virtual string Naziv_profila { get; set; }
        public virtual string Naziv_ogranicenja { get; set; }
        public virtual Profil Profil { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            OgranicenjeSadrzaja x = (OgranicenjeSadrzaja)obj;
            return ID_naloga == x.ID_naloga && Naziv_profila == x.Naziv_profila && Naziv_ogranicenja == x.Naziv_ogranicenja; ;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_naloga.GetHashCode();
                if (Naziv_profila != null) hash = hash * 23 + Naziv_profila.GetHashCode();
                if (Naziv_ogranicenja != null) hash = hash * 23 + Naziv_ogranicenja.GetHashCode();
                return hash;
            }
        }
    }
}

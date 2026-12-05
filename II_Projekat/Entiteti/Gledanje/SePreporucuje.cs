using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{

    public class SePreporucuje
    {
        public virtual int ID_sadrzaja { get; set; }
        public virtual int ID_naloga { get; set; }
        public virtual string Naziv_profila { get; set; }
        public virtual Sadrzaj Sadrzaj { get; set; }
        public virtual Profil Profil { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            SePreporucuje x = (SePreporucuje)obj;
            return ID_sadrzaja == x.ID_sadrzaja && ID_naloga == x.ID_naloga && Naziv_profila == x.Naziv_profila; ;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_sadrzaja.GetHashCode();
                hash = hash * 23 + ID_naloga.GetHashCode();
                if (Naziv_profila != null) hash = hash * 23 + Naziv_profila.GetHashCode();
                return hash;
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Zanr
    {
        public virtual int ID_sadrzaja { get; set; }
        public virtual string Zanr_naziv { get; set; }
        public virtual Sadrzaj Sadrzaj { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Zanr x = (Zanr)obj;
            return ID_sadrzaja == x.ID_sadrzaja && Zanr_naziv == x.Zanr_naziv; ;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_sadrzaja.GetHashCode();
                if (Zanr_naziv != null) hash = hash * 23 + Zanr_naziv.GetHashCode();
                return hash;
            }
        }
    }
}

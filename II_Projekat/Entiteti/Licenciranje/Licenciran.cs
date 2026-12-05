using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Licenciran
    {
        public virtual int ID_sadrzaja { get; set; }
        public virtual int ID_licence { get; set; }
        public virtual Sadrzaj Sadrzaj { get; set; }
        public virtual Licenca Licenca { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Licenciran x = (Licenciran)obj;
            return ID_sadrzaja == x.ID_sadrzaja && ID_licence == x.ID_licence; ;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_sadrzaja.GetHashCode();
                hash = hash * 23 + ID_licence.GetHashCode();
                return hash;
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Nagrada
    {
        public virtual int ID_filma { get; set; }
        public virtual string Naziv_nagrade { get; set; }
        public virtual Film Film { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Nagrada x = (Nagrada)obj;
            return ID_filma == x.ID_filma && Naziv_nagrade == x.Naziv_nagrade; ;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_filma.GetHashCode();
                if (Naziv_nagrade != null) hash = hash * 23 + Naziv_nagrade.GetHashCode();
                return hash;
            }
        }
    }
}

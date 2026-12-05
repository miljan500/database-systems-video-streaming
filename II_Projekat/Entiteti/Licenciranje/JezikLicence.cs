using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class JezikLicence
    {
        public virtual int ID_licence { get; set; }
        public virtual string Naziv_jezika { get; set; }
        public virtual Licenca Licenca { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            JezikLicence x = (JezikLicence)obj;
            return ID_licence == x.ID_licence && Naziv_jezika == x.Naziv_jezika; ;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_licence.GetHashCode();
                if (Naziv_jezika != null) hash = hash * 23 + Naziv_jezika.GetHashCode();
                return hash;
            }
        }
    }
}

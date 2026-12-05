using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class RegionLicence
    {
        public virtual int ID_licence { get; set; }
        public virtual string Naziv_regiona { get; set; }
        public virtual Licenca Licenca { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            RegionLicence x = (RegionLicence)obj;
            return ID_licence == x.ID_licence && Naziv_regiona == x.Naziv_regiona; ;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_licence.GetHashCode();
                if (Naziv_regiona != null) hash = hash * 23 + Naziv_regiona.GetHashCode();
                return hash;
            }
        }
    }
}

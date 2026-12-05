using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class RegionPaketa
    {
        public virtual int ID_paketa { get; set; }
        public virtual string Region { get; set; }
        public virtual Paket Paket { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            RegionPaketa x = (RegionPaketa)obj;
            return ID_paketa == x.ID_paketa && Region == x.Region; ;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_paketa.GetHashCode();
                if (Region != null) hash = hash * 23 + Region.GetHashCode();
                return hash;
            }
        }
    }
}

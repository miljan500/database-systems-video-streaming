using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class OgranicenjeDistribucije
    {
        public virtual int ID_licence { get; set; }
        public virtual string Naziv_ogranicenja { get; set; }
        public virtual Licenca Licenca { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            OgranicenjeDistribucije x = (OgranicenjeDistribucije)obj;
            return ID_licence == x.ID_licence && Naziv_ogranicenja == x.Naziv_ogranicenja; ;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_licence.GetHashCode();
                if (Naziv_ogranicenja != null) hash = hash * 23 + Naziv_ogranicenja.GetHashCode();
                return hash;
            }
        }
    }
}

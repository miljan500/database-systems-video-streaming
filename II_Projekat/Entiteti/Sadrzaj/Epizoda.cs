using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Epizoda
    {
        public virtual int ID_serije { get; set; }
        public virtual int Redni_broj_sezone { get; set; }
        public virtual int Redni_broj_epizode { get; set; }
        public virtual Sezona Sezona { get; set; }
        public virtual string Naslov { get; set; }
        public virtual string Opis { get; set; }
        public virtual DateTime Datum_objave { get; set; }
        public virtual int Trajanje { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Epizoda x = (Epizoda)obj;
            return ID_serije == x.ID_serije &&
                   Redni_broj_sezone == x.Redni_broj_sezone &&
                   Redni_broj_epizode == x.Redni_broj_epizode;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + ID_serije.GetHashCode();
                hash = hash * 23 + Redni_broj_sezone.GetHashCode();
                hash = hash * 23 + Redni_broj_epizode.GetHashCode();
                return hash;
            }
        }
    }
}

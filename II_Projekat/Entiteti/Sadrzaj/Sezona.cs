using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Sezona
    {
        public virtual int ID_serije { get; set; }
        public virtual int Redni_broj_sezone { get; set; }
        public virtual Serija Serija { get; set; }
        public virtual string Naslov { get; set; }
        public virtual string Opis { get; set; }
        public virtual DateTime Datum_objave { get; set; }
        public virtual DateTime Datum_zavrsetka { get; set; }
        public virtual IList<Epizoda> Epizode { get; set; }

        public Sezona()
        {
            Epizode = new List<Epizoda>();
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Sezona x = (Sezona)obj;
            return ID_serije == x.ID_serije && Redni_broj_sezone == x.Redni_broj_sezone;
        }

        public override int GetHashCode()
        {
            unchecked { return 17 * 23 + ID_serije.GetHashCode() * 23 + Redni_broj_sezone.GetHashCode(); }
        }
    }
}

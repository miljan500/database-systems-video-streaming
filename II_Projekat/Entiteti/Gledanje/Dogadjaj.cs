using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Dogadjaj
    {
        public virtual int ID_gledanja { get; set; }
        public virtual int Redni_broj_dogadjaja { get; set; }
        public virtual Gledanje Gledanje { get; set; }
        public virtual DateTime Vreme_dogadjaja { get; set; }
        public virtual string Tip_dogadjaja { get; set; }
        public virtual DateTime? Premotano_na { get; set; }
        public virtual string? Prethodni_kvalitet { get; set; }
        public virtual string? Novi_kvalitet { get; set; }
        public virtual string? Opis_problema { get; set; }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Dogadjaj x = (Dogadjaj)obj;
            return ID_gledanja == x.ID_gledanja &&
                   Redni_broj_dogadjaja == x.Redni_broj_dogadjaja;
        }

        public override int GetHashCode()
        {
            unchecked { return 17 * 23 + ID_gledanja.GetHashCode() * 23 + Redni_broj_dogadjaja.GetHashCode(); }
        }
    }
}

using System;
using System.Collections.Generic;

namespace SBP2.Entiteti
{
    public class IstorijaPretplata
    {
        public virtual int ID_istorije { get; set; }
        public virtual string Tip_promene { get; set; }
        public virtual DateTime Datum { get; set; }
        public virtual Nalog Nalog { get; set; }
        public virtual Paket Paket { get; set; }
    }
}

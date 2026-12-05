using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class PrenosUzivo : Sadrzaj
    {
        public virtual int ID_sadrzaja { get; set; }
        public virtual DateTime Vreme_pocetka { get; set; }
        public virtual string Kanal_emitovanja { get; set; }
        public virtual string Status_prenosa { get; set; }
        public virtual bool Dostupnost_naknadnog_gledanja { get; set; }
    }
}

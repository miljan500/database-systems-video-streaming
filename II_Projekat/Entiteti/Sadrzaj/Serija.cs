using System;
using System.Collections.Generic;

namespace SBP2.Entiteti
{
    public class Serija : Sadrzaj
    {
        public virtual int ID_sadrzaja { get; set; }
        public virtual IList<Sezona> Sezone { get; set; }

        public Serija()
        {
            Sezone = new List<Sezona>();
        }
    }
}

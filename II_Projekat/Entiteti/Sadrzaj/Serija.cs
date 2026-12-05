using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Serija : Sadrzaj
    {
        public virtual IList<Sezona> Sezone { get; set; }

        public Serija()
        {
            Sezone = new List<Sezona>();
        }
    }
}

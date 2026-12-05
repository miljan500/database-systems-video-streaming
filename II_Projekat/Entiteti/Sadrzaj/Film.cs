using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Film : Sadrzaj
    {
        public virtual int ID_sadrzaja { get; set; }
        public virtual string Reziser { get; set; }
        public virtual int Trajanje { get; set; }
        public virtual string Scenarista { get; set; }
        public virtual IList<Nagrada> Nagrade { get; set; }

        public Film()
        {
            Nagrade = new List<Nagrada>();
        }
    }
}

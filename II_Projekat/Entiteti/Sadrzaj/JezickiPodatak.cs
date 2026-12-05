using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class JezickiPodatak
    {
        public virtual int ID_jezickog_podatka { get; set; }
        public virtual string Fajl { get; set; }
        public virtual string Tip_podatka { get; set; }
        public virtual string Jezik { get; set; }
        public virtual string Verzija { get; set; }
        public virtual string Tip_sadrzaja { get; set; }

        public virtual Epizoda Epizoda { get; set; }
        public virtual Film Film { get; set; }
        public virtual PrenosUzivo Prenos { get; set; }
    }
}

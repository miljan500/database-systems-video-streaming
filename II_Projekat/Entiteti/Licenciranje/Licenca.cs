using System;
using System.Collections.Generic;

namespace SBP_VideoStreaming.Entiteti
{
    public class Licenca
    {
        public virtual int ID_licence { get; set; }
        public virtual string Nosilac_prava { get; set; }
        public virtual DateTime Datum_od { get; set; }
        public virtual DateTime? Datum_do { get; set; }
        public virtual bool Ekskluzivnost { get; set; }
        public virtual bool Vremenski_ograniceno { get; set; }
        public virtual string Tip_prava { get; set; }

        public virtual IList<Licenciran> Sadrzaji { get; set; }
        public virtual IList<OgranicenjeDistribucije> OgranicenjaDistribucije { get; set; }
        public virtual IList<JezikLicence> Jezici { get; set; }
        public virtual IList<RegionLicence> RegioniPokrivanja { get; set; }

        public Licenca()
        {
            Sadrzaji = new List<Licenciran>();
            OgranicenjaDistribucije = new List<OgranicenjeDistribucije>();
            Jezici = new List<JezikLicence>();
            RegioniPokrivanja = new List<RegionLicence>();
        }
    }
}

using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class JezickiPodatakMap : ClassMap<JezickiPodatak>
    {
        public JezickiPodatakMap()
        {
            Table("JEZICKI_PODATAK");

            Id(x => x.ID_jezickog_podatka)
                .Column("ID_jezickog_podatka")
                .GeneratedBy.TriggerIdentity();

            Map(x => x.Fajl).Column("Fajl");
            Map(x => x.Tip_podatka).Column("Tip_podatka");
            Map(x => x.Jezik).Column("Jezik");
            Map(x => x.Verzija).Column("Verzija");
            Map(x => x.Tip_sadrzaja).Column("Tip_sadrzaja");

            References(x => x.Epizoda)
                .Columns("ID_serije", "Redni_broj_sezone", "Redni_broj_epizode");

            References(x => x.Film)
                .Column("ID_filma");

            References(x => x.Prenos)
                .Column("ID_prenosa");
         }
    }
}

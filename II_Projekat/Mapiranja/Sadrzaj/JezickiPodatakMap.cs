using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class JezickiPodatakMap : ClassMap<JezickiPodatak>
    {
        public JezickiPodatakMap()
        {
            Table("JEZICKI_PODATAK");

            Id(x => x.ID_jezickog_podatka)
                .Column("ID_jezickog_podatka")
                .GeneratedBy.Assigned();

            Map(x => x.Fajl).Column("Fajl");
            Map(x => x.Tip_podatka).Column("Tip_podatka");
            Map(x => x.Jezik).Column("Jezik");
            Map(x => x.Verzija).Column("Verzija");
            Map(x => x.Tip_sadrzaja).Column("Tip_sadrzaja");

            References(x => x.Epizoda)
                .Columns("ID_serije", "Redni_broj_sezone", "Redni_broj_epizode")
                .LazyLoad();

            References(x => x.Film)
                .Column("ID_filma")
                .LazyLoad();

            References(x => x.Prenos)
                .Column("ID_prenosa")
                .LazyLoad();
        }
    }
}

using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class IstorijaPretplataMap : ClassMap<IstorijaPretplata>
    {
        public IstorijaPretplataMap()
        {
            Table("ISTORIJA_PRETPLATA");

            Id(x => x.ID_istorije)
                .Column("ID_istorije")
                .GeneratedBy.Assigned();

            Map(x => x.Tip_promene).Column("Tip_promene");
            Map(x => x.Datum).Column("Datum");

            References(x => x.Nalog)
                .Column("ID_naloga")
                .LazyLoad();

            References(x => x.Paket)
                .Column("ID_paketa")
                .LazyLoad();
        }
    }
}

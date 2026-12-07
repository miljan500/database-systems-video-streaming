using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class IstorijaPretplataMap : ClassMap<IstorijaPretplata>
    {
        public IstorijaPretplataMap()
        {
            Table("ISTORIJA_PRETPLATA");

            Id(x => x.ID_istorije)
                .Column("ID_istorije")
                .GeneratedBy.TriggerIdentity();

            Map(x => x.Tip_promene).Column("Tip_promene");
            Map(x => x.Datum).Column("Datum");

            References(x => x.Nalog)
                .Column("ID_naloga");

            References(x => x.Paket)
                .Column("ID_paketa");
        }
    }
}

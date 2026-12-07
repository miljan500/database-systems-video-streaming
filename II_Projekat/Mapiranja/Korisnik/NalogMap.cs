using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class NalogMap : ClassMap<Nalog>
    {
        public NalogMap()
        {
            Table("NALOG");

            Id(x => x.ID_naloga)
                .Column("ID_naloga")
                .GeneratedBy.TriggerIdentity();

            Map(x => x.Email).Column("Email");
            Map(x => x.Datum_registracije).Column("Datum_registracije");
            Map(x => x.Drzava).Column("Drzava");
            Map(x => x.Nacin_registracije).Column("Nacin_registracije");
            Map(x => x.Status).Column("Status");
            Map(x => x.Jezik).Column("Jezik");
            Map(x => x.Tip_naloga).Column("Tip_naloga");
            Map(x => x.Tip_placanja).Column("Tip_placanja");

            References(x => x.TrenutniPaket)
                .Column("ID_trenutnog_paketa");

            HasMany(x => x.IstorijePretplate)
                .KeyColumn("ID_naloga")
                .Inverse()
                .Cascade.AllDeleteOrphan();

            HasMany(x => x.Profili)
                .KeyColumn("ID_naloga")
                .Inverse()
                .Cascade.AllDeleteOrphan();
        }
    }
}

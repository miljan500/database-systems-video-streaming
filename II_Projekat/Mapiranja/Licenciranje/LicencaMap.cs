using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class LicencaMap : ClassMap<Licenca>
    {
        public LicencaMap()
        {
            Table("LICENCA");

            Id(x => x.ID_licence)
                .Column("ID_licence")
                .GeneratedBy.TriggerIdentity();

            Map(x => x.Nosilac_prava).Column("Nosilac_prava");
            Map(x => x.Datum_od).Column("Datum_od");
            Map(x => x.Datum_do).Column("Datum_do");
            Map(x => x.Ekskluzivnost).Column("Ekskluzivnost");
            Map(x => x.Vremenski_ograniceno).Column("Vremenski_ograniceno");
            Map(x => x.Tip_prava).Column("Tip_prava");

            HasMany(x => x.Sadrzaji)
                .KeyColumn("ID_licence")
                .Inverse();

            HasMany(x => x.OgranicenjaDistribucije)
                .KeyColumn("ID_licence")
                .Inverse()
                .Cascade.AllDeleteOrphan();

            HasMany(x => x.Jezici)
                .KeyColumn("ID_licence")
                .Inverse()
                .Cascade.AllDeleteOrphan();

            HasMany(x => x.RegioniPokrivanja)
                .KeyColumn("ID_licence")
                .Inverse()
                .Cascade.AllDeleteOrphan();
        }
    }
}

using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class PaketMap : ClassMap<Paket>
    {
        public PaketMap()
        {
            Table("PAKET");

            Id(x => x.ID_paketa)
                .Column("ID_paketa")
                .GeneratedBy.Assigned();

            Map(x => x.Naziv).Column("Naziv");
            Map(x => x.Cena).Column("Cena");
            Map(x => x.Valuta).Column("Valuta");
            Map(x => x.Dostupnost_preuzimanja).Column("Dostupnost_preuzimanja");
            Map(x => x.Tip_paketa).Column("Tip_paketa");
            Map(x => x.Broj_uredjaja).Column("Broj_uredjaja");
            Map(x => x.Rezolucija).Column("Rezolucija");

            HasMany(x => x.Nalozi)
                .KeyColumn("ID_trenutnog_paketa")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();

            HasMany(x => x.IstorijePretplate)
                .KeyColumn("ID_paketa")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();

            HasMany(x => x.RegioniVazenja)
                .KeyColumn("ID_paketa")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();
        }
    }
}

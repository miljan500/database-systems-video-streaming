using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class SadrzajMap : ClassMap<Sadrzaj>
    {
        public SadrzajMap()
        {
            Table("SADRZAJ");

            Id(x => x.ID_sadrzaja)
                .Column("ID_sadrzaja")
                .GeneratedBy.Assigned();

            Map(x => x.Naslov).Column("Naslov");
            Map(x => x.Originalni_naslov).Column("Originalni_naslov");
            Map(x => x.Opis).Column("Opis");
            Map(x => x.Godina_produkcije).Column("Godina_produkcije");
            Map(x => x.Originalni_jezik).Column("Originalni_jezik");
            Map(x => x.Zemlja_porekla).Column("Zemlja_porekla");
            Map(x => x.Uzrastna_oznaka).Column("Uzrastna_oznaka");
            Map(x => x.Status_objave).Column("Status_objave");

            HasMany(x => x.Gledanja)
                .KeyColumn("ID_sadrzaja")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();

            HasMany(x => x.Licence)
                .KeyColumn("ID_sadrzaja")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();

            HasMany(x => x.Preporuke)
                .KeyColumn("ID_sadrzaja")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();

            HasMany(x => x.Zanrovi)
                .KeyColumn("ID_sadrzaja")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();
        }
    }
}

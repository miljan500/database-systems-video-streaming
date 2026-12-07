using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class SadrzajMap : ClassMap<Sadrzaj>
    {
        public SadrzajMap()
        {
            Table("SADRZAJ");

            Id(x => x.ID_sadrzaja)
                .Column("ID_sadrzaja")
                .GeneratedBy.TriggerIdentity();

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
                .Cascade.AllDeleteOrphan();

            HasMany(x => x.Licence)
                .KeyColumn("ID_sadrzaja")
                .Inverse();

            HasMany(x => x.Preporuke)
                .KeyColumn("ID_sadrzaja")
                .Inverse()
                .Cascade.AllDeleteOrphan();

            HasMany(x => x.Zanrovi)
                .KeyColumn("ID_sadrzaja")
                .Inverse();
        }
    }
}

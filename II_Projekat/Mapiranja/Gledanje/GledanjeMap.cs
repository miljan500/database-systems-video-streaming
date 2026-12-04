using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class GledanjeMap : ClassMap<Gledanje>
    {
        public GledanjeMap()
        {
            Table("GLEDANJE");

            Id(x => x.ID_gledanja)
                .Column("ID_gledanja")
                .GeneratedBy.Assigned();

            Map(x => x.Kvalitet_rezolucije).Column("Kvalitet_rezolucije");
            Map(x => x.Tip_uredjaja).Column("Tip_uredjaja");
            Map(x => x.Lokacija_pristupa).Column("Lokacija_pristupa");
            Map(x => x.Vreme_pocetka).Column("Vreme_pocetka");
            Map(x => x.Vreme_zavrsetka).Column("Vreme_zavrsetka");

            References(x => x.Sadrzaj)
                .Column("ID_sadrzaja")
                .LazyLoad();

            References(x => x.Profil)
                .Columns("ID_naloga", "Naziv_profila")
                .LazyLoad();

            HasMany(x => x.Dogadjaji)
                .KeyColumn("ID_gledanja")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();
        }
    }
}

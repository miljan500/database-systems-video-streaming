using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
{
    public class GledanjeMap : ClassMap<Gledanje>
    {
        public GledanjeMap()
        {
            Table("GLEDANJE");

            Id(x => x.ID_gledanja)
                .Column("ID_gledanja")
                .GeneratedBy.TriggerIdentity();

            Map(x => x.Kvalitet_rezolucije).Column("Kvalitet_rezolucije");
            Map(x => x.Tip_uredjaja).Column("Tip_uredjaja");
            Map(x => x.Lokacija_pristupa).Column("Lokacija_pristupa");
            Map(x => x.Vreme_pocetka).Column("Vreme_pocetka");
            Map(x => x.Vreme_zavrsetka).Column("Vreme_zavrsetka");

            References(x => x.Sadrzaj)
                .Column("ID_sadrzaja");

            References(x => x.Profil)
                .Columns("ID_naloga", "Naziv_profila");

            HasMany(x => x.Dogadjaji)
                .KeyColumn("ID_gledanja")
                .Inverse()
                .Cascade.AllDeleteOrphan();
        }
    }
}

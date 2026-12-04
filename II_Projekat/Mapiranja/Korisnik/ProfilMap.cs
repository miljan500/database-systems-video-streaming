using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class ProfilMap : ClassMap<Profil>
    {
        public ProfilMap()
        {
            Table("PROFIL");

            CompositeId()
                .KeyProperty(x => x.ID_naloga, "ID_naloga")
                .KeyProperty(x => x.Naziv_profila, "Naziv_profila");

            References(x => x.Nalog)
                .Column("ID_naloga")
                .Not.Insert()
                .Not.Update();

            Map(x => x.Tip_profila).Column("Tip_profila");

            HasMany(x => x.Gledanja)
                .KeyColumns.Add("ID_naloga", "Naziv_profila")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();

            HasMany(x => x.Preporuke)
                .KeyColumns.Add("ID_naloga", "Naziv_profila")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();

            HasMany(x => x.OgranicenjaSadrzaja)
                .KeyColumns.Add("ID_naloga", "Naziv_profila")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();
        }
    }
}

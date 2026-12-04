using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class FilmMap : SubclassMap<Film>
    {
        public FilmMap()
        {
            Table("FILM");

            KeyColumn("ID_sadrzaja");

            Map(x => x.Reziser).Column("Reziser");
            Map(x => x.Trajanje).Column("Trajanje");
            Map(x => x.Scenarista).Column("Scenarista");

            HasMany(x => x.Nagrade)
                .KeyColumn("ID_filma")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();
        }
    }
}

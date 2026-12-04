using FluentNHibernate.Mapping;
using SBP2.Entiteti;

namespace SBP2.Mapiranja
{
    public class SerijaMap : SubclassMap<Serija>
    {
        public SerijaMap()
        {
            Table("SERIJA");

            KeyColumn("ID_sadrzaja");

            HasMany(x => x.Sezone)
                .KeyColumn("ID_serije")
                .Inverse()
                .Cascade.AllDeleteOrphan()
                .LazyLoad()
                .AsBag();
        }
    }
}

using FluentNHibernate.Mapping;
using SBP_VideoStreaming.Entiteti;

namespace SBP_VideoStreaming.Mapiranja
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
                .Cascade.AllDeleteOrphan();
        }
    }
}

using b00kies.src.Domain.Generos.Entities;
using FluentNHibernate.Mapping;

namespace b00kies.src.Infra.Generos.Mappings
{
    public class GeneroMap : ClassMap<Genero>
    {
        public GeneroMap()
        {
            Schema("B00KIES");
            Table("GENERO");
            Id(x => x.Id).Column("ID");
            Map(x => x.Nome).Column("NOME");
            Map(x => x.Ativo).Column("ATIVO");
        }
    }
}
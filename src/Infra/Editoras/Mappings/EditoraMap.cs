using b00kies.src.Domain.Editoras.Entities;
using FluentNHibernate.Mapping;

namespace b00kies.src.Infra.Editoras.Mappings
{
    public class EditoraMap : ClassMap<Editora>
    {
        public EditoraMap()
        {
            Schema("B00KIES");
            Table("EDITORA");

            Id(x => x.Id).Column("ID");
            Map(x => x.Nome).Column("NOME");
            Map(x=> x.Ativo).Column("ATIVO");
        }
    }
}
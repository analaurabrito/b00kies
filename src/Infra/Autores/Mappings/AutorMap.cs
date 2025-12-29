using b00kies.src.Domain.Autores.Entities;
using FluentNHibernate.Mapping;


namespace b00kies.src.Infra.Autores.Mappings
{
    public class AutorMap : ClassMap<Autor>
    {
        public AutorMap()
        {
            Schema("B00KIES");
            Table("AUTOR");

            Id(x => x.Id).Column("ID");
            Map(x => x.Nome).Column("NOME");
            Map(x => x.Ativo).Column("Ativo");

        }
    }
}
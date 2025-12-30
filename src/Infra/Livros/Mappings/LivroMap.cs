using b00kies.src.Domain.Livros.Entities;
using b00kies.src.Domain.Livros.Enums;
using FluentNHibernate.Mapping;

namespace b00kies.src.Infra.Livros.Mappings
{
    public class LivroMap : ClassMap<Livro>
    {
        public LivroMap()
        {
            Schema("B00KIES");
            Table("LIVRO");

            Id(x => x.Id).Column("ID");
            Map(x => x.Nome).Column("NOME");
            References(x => x.Autor, "IDAUTOR");
            References(x => x.Editora, "IDEDITORA");
            Map(x => x.NumeroPaginas).Column("NUMEROPAGINAS");
            Map(x => x.Avaliação).Column("AVALIACAO");
            Map(x => x.Favoritado).Column("FAVORITADO");
            Map(x => x.NaEstante).Column("NAESTANTE");
            Map(x => x.StatusLeitura).Column("STATUSLEITURA").CustomType<StatusLeituraEnum>();
            Map(x => x.Blurb).Column("BLURB");
            Map(x => x.Ativo).Column("ATIVO");

        }
    }
}
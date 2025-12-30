using b00kies.src.Domain.HistoricosLeituras.Entities;
using b00kies.src.Domain.HistoricosLeituras.Enums;
using FluentNHibernate.Mapping;

namespace b00kies.src.Infra.HistoricosLeituras.Mappings
{
    public class HistoricoLeituraMap : ClassMap<HistoricoLeitura>
    {
        public HistoricoLeituraMap()
        {
            Schema("B00KIES");
            Table("HISTORICOLEITURA");

            Id(x => x.Id).Column("ID");
            References(x => x.Livro, "IDLIVRO");
            Map(x => x.DataInicio).Column("DATAINICIO");
            Map(x => x.DataTermino).Column("DATATERMINO");
            Map(x => x.StatusLeitura).Column("STATUSLEITURA").CustomType<StatusLeituraEnum>();
            Map(x => x.Ativo).Column("ATIVO");
        }
    }
}
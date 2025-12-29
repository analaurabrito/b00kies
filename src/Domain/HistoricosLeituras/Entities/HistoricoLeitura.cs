using b00kies.src.Domain.HistoricosLeituras.Enums;

namespace b00kies.src.Domain.HistoricosLeituras.Entities
{
    public class HistoricoLeitura
    {
        public virtual int Id { get; protected set; }
        public virtual Livro Livro { get; protected set; }
        public virtual DateTime DataInicio { get; protected set; }
        public virtual DateTime DataTermino { get; protected set; }
        public virtual StatusLeituraEnum StatusLeitura { get; protected set; }
        public virtual Boolean Ativo { get; protected set; }
    }
}
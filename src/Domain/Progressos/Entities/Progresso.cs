using b00kies.src.CrossCutting.Exceptions;
using b00kies.src.Domain.HistoricosLeituras.Entities;

namespace b00kies.src.Domain.Progressos.Entities
{
    public class Progresso
    {
        public virtual int Id { get; protected set; }
        public virtual HistoricoLeitura HistoricoLeitura { get; protected set; }
        public virtual DateTime DataRegistro { get; protected set; }
        public virtual int PaginasLidas { get; protected set; }
        public virtual Boolean Ativo { get; protected set; }

        protected Progresso()
        {

        }

        public Progresso (HistoricoLeitura historicoLeitura, DateTime dataRegistro, int paginasLidas)
        {
            SetHistoricoLeitura(historicoLeitura);
            SetDataRegistro(dataRegistro);
            SetPaginasLidas(paginasLidas);
            SetAtivo(true);
        }

        public virtual void SetHistoricoLeitura(HistoricoLeitura historicoLeitura)
        {
            if(historicoLeitura is null)
            {
                throw new AtributoObrigatorioException("Histórico Leitura");
            }

            HistoricoLeitura = historicoLeitura;
        }

        public virtual void SetDataRegistro(DateTime dataRegistro)
        {
            if(dataRegistro < DateTime.MinValue)
            {
                throw new AtributoInvalidoException("Data Registro");
            }

            DataRegistro = dataRegistro;
        }

        public virtual void SetPaginasLidas(int paginasLidas)
        {
            if(paginasLidas < 0)
            {
                throw new AtributoInvalidoException("Páginas lidas");
            }

            PaginasLidas = paginasLidas;
        }

        public virtual void SetAtivo(Boolean ativo)
        {
            Ativo = ativo;
        }
    }
}
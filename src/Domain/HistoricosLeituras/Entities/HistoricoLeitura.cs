using b00kies.src.CrossCutting.Exceptions;
using b00kies.src.Domain.HistoricosLeituras.Enums;
using b00kies.src.Domain.Livros.Entities;

namespace b00kies.src.Domain.HistoricosLeituras.Entities
{
    public class HistoricoLeitura
    {
        public virtual int Id { get; protected set; }
        public virtual DateTime DataInicio { get; protected set; }
        public virtual DateTime? DataTermino { get; protected set; }
        public virtual StatusLeituraEnum StatusLeitura { get; protected set; }
        public virtual bool Ativo { get; protected set; }
        public virtual Livro Livro { get; private set; }

        protected HistoricoLeitura()
        {

        }

        public HistoricoLeitura(Livro livro)
        {
            SetDataInicio(DateTime.Today);
            SetStatusLeitura(StatusLeituraEnum.Lendo);
            Livro = livro;
            Ativar();
        }

        public virtual void SetDataInicio(DateTime dataInicio)
        {
            if(dataInicio < DateTime.MinValue)
            {
                throw new AtributoInvalidoException("Data de Início");
            }

            DataInicio = dataInicio;
        }

        public virtual void SetDataTermino(DateTime dataTermino)
        {
            if(dataTermino < DateTime.MinValue)
            {
                throw new AtributoInvalidoException("Data de Término");
            }

            DataTermino = dataTermino;
        }

        public virtual void SetStatusLeitura(StatusLeituraEnum status)
        {
            if(!Enum.IsDefined(status))
            {
                throw new AtributoInvalidoException("Status de Leitura");
            }

            StatusLeitura = status;
        }

        public virtual void Ativar()
        {
            Ativo = true;
        }

        public virtual void Inativar()
        {
            Ativo = false;
        }
    }
}
using b00kies.src.CrossCutting.Exceptions;

namespace b00kies.src.Domain.Autores.Entities
{
    public class Autor
    {
        public virtual int Id { get; private set; }
        public virtual string Nome { get; private set; }
        public virtual bool Ativo { get; private set; }

        protected Autor()
        {

        }

        public Autor(string nome)
        {
            SetNome(nome);
            Ativar();
        }

        public virtual void SetNome(string nome)
        {
            if(string.IsNullOrWhiteSpace(nome))
            {
                throw new AtributoObrigatorioException("Nome");
            }

            if(nome.Length < 3 || nome.Length > 255)
            {
                throw new TamanhoDeAtributoInvalidoException("Nome", 3, 255);
            }
            Nome = nome;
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
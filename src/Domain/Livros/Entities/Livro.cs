using b00kies.src.CrossCutting.Exceptions;
using b00kies.src.Domain.Autores.Entities;
using b00kies.src.Domain.Editoras.Entities;
using b00kies.src.Domain.Livros.Enums;

namespace b00kies.src.Domain.Livros.Entities
{
    public class Livro
    {
        public virtual int Id { get; private set; }
        public virtual string Nome { get; private set; }
        public virtual Autor Autor { get; private set; }
        public virtual Editora Editora { get; private set; }
        public virtual int NumeroPaginas { get; private set; }
        public virtual decimal Avaliação { get; private set; }
        public virtual bool Favoritado { get; private set; }
        public virtual bool NaEstante { get; private set; }
        public virtual StatusLeituraEnum StatusLeitura { get; private set; }
        public virtual string Blurb { get; private set; }
        public virtual bool Ativo { get; private set; }

        protected Livro()
        {

        }

        public Livro(string nome, Autor autor, Editora editora, int numeroPaginas)
        {
            SetNome(nome);
            SetAutor(autor);
            SetEditora(editora);
            SetNumeroPaginas(numeroPaginas);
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

        public virtual void SetAutor(Autor autor)
        {
            if(autor is null)
            {
                throw new AtributoObrigatorioException("Autor");
            }
            Autor = autor;
        }

        public virtual void SetEditora(Editora editora)
        {
            if(editora is null)
            {
                throw new AtributoObrigatorioException("Editora");
            }
            Editora = editora;
        }

        public virtual void SetNumeroPaginas(int numeroPaginas)
        {
            if(numeroPaginas < 0)
            {
                throw new TamanhoDeAtributoInvalidoException("Número de Páginas", 0);
            }
            NumeroPaginas = numeroPaginas;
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
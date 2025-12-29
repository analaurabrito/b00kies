using b00kies.src.CrossCutting.Exceptions;
using b00kies.src.Domain.Generos.Entities;
using b00kies.src.Domain.Livros.Entities;

namespace b00kies.src.Domain.GenerosLivros.Entities
{
    public class GeneroLivro
    {
        public virtual Livro Livro { get; protected set; }
        public virtual Genero Genero { get; protected set; }

        protected GeneroLivro()
        {

        }

        public GeneroLivro(Livro livro, Genero genero)
        {
            SetLivro(livro);
            SetGenero(genero);
        }

        public void SetLivro(Livro livro)
        {
            if(livro is null)
            {
                throw new AtributoObrigatorioException("Livro");
            }

            Livro = livro;
        }

        public void SetGenero(Genero genero)
        {
            if(genero is null)
            {
                throw new AtributoObrigatorioException("Gênero");
            }

            Genero = genero;
        }
    }
}
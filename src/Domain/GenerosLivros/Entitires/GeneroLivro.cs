using b00kies.src.Domain.Generos.Entities;
using b00kies.src.Domain.Livros.Entities;

namespace b00kies.src.Domain.GenerosLivros.Entitires
{
    public class GeneroLivro
    {
        public virtual Livro Livro { get; protected set; }
        public virtual Genero Genero { get; protected set; }
    }
}
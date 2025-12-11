namespace b00kies.src.CrossCutting.Exceptions
{
    public class AtributoObrigatorioException : DominioException
    {
        public AtributoObrigatorioException()
        {
        }
        public AtributoObrigatorioException(string atributo) : base(atributo + " é obrigatório")
        {
        }
    }

}
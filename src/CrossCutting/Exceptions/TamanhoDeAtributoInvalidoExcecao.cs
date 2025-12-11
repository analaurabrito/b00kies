using System.Text;

namespace b00kies.src.CrossCutting.Exceptions
{
    [Serializable]
    public class TamanhoDeAtributoInvalidoException : DominioException
    {
        public TamanhoDeAtributoInvalidoException()
        {
        }
        public TamanhoDeAtributoInvalidoException(string atributo) : base(MontaMensagemErro(atributo, null, null))
        {
        }
        public TamanhoDeAtributoInvalidoException(string atributo, int? tamanhoMinimo, int? tamanhoMaximo) : base(MontaMensagemErro(atributo, tamanhoMinimo, tamanhoMaximo))
        {
        }
        public TamanhoDeAtributoInvalidoException(string atributo, int tamanhoMinimo) : base(MontaMensagemErro(atributo, tamanhoMinimo, null))
        {
        }
        private static string MontaMensagemErro(string atributo, int? tamanhoMinimo, int? tamanhoMaximo)
        {
            StringBuilder sb = new("Tamanho do campo " + atributo + " inválido.");
            if (tamanhoMinimo.HasValue)
            {
                sb.Append(" Tamanho mínimo: ");
                sb.Append(tamanhoMinimo.Value);
                sb.Append('.');
            }
            if (tamanhoMaximo.HasValue)
            {
                sb.Append(" Tamanho máximo: ");
                sb.Append(tamanhoMaximo.Value);
                sb.Append('.');
            }
            return sb.ToString();
        }
    }
}
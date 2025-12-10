using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
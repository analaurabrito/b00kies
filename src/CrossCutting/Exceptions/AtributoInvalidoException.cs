using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace b00kies.src.CrossCutting.Exceptions
{
    [Serializable]
    public class AtributoInvalidoException : DominioException
    {
        public AtributoInvalidoException(string atributo)
            : base(atributo + (" é inválido"))
        {
        }

        protected AtributoInvalidoException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

    }
}
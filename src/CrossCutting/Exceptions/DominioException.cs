using System;
using System.Runtime.Serialization;

namespace b00kies.src.CrossCutting.Exceptions
{
    [Serializable]
    public class DominioException : Exception
    {
        public DominioException() { }

        public DominioException(string mensagem) : base(mensagem) { }

        public DominioException(string mensagem, Exception innerException) 
            : base(mensagem, innerException) { }

        // Construtor usado na (de)serialização
        protected DominioException(SerializationInfo info, StreamingContext context)
#pragma warning disable SYSLIB0051 // Type or member is obsolete
            : base(info, context) { }
#pragma warning restore SYSLIB0051 // Type or member is obsolete
    }
}
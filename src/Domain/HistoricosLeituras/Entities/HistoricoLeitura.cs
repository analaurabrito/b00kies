using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace b00kies.src.Domain.HistoricosLeituras.Entities
{
    public class HistoricoLeitura
    {
        public virtual int Id { get; private set; }
        public virtual Livro Livro { get; private set; }
        
    }
}
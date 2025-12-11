using System.ComponentModel;

namespace b00kies.src.Domain.Livro.Enums
{
    public enum StatusLeituraEnum
    {
        [Description("Não lido")]
        NãoLido = 1,
        [Description("Lido")]
        Lido = 2,
        [Description("Lendo")]
        Lendo = 3,
        [Description("Abandonado")]
        Abandonado = 4
    }
}
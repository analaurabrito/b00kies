using System.ComponentModel;

namespace b00kies.src.Domain.Livros.Enums
{
    public enum StatusLeituraEnum
    {
        [Description("Abandonado")]
        Abandonado = 1,
        [Description("Lido")]
        Lido = 2,
        [Description("Lendo")]
        Lendo = 3,
        [Description("Não Lido")]
        NaoLido = 4
    }
}
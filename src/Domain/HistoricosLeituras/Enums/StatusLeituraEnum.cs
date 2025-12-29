using System.ComponentModel;

namespace b00kies.src.Domain.HistoricosLeituras.Enums
{
    public enum StatusLeituraEnum
    {
        [Description("Abandonado")]
        Abandonado = 1,
        [Description("Lido")]
        Lido = 2,
        [Description("Lendo")]
        Lendo = 3
    }
}
namespace BankApp.Core.Models.Gateway
{
    public class ConsultaAgendamentosContaRequest
    {
        public string CodColigada { get; init; }
        public string CodAgencia { get; init; }
        public string NroConta { get; init; }
        public string DataLctoIni { get; init; }
        public string DataLctoFim { get; init; }
        public string TipoLcto { get; init; }
    }

    public class ConsultaAgendamentosContaResponse
    {
        public string GetDataLcto { get; init; }
        public string GetNatureza { get; init; }
        public string GetTipoLcto { get; init; }
        public string GetCodHist { get; init; }
        public string GetDescricao { get; init; }
        public decimal GetValor { get; init; }
        public string GetNsu { get; init; }
        public string GetDataReg { get; init; }
        public string GetDataOperacao { get; init; }
        public string GetComplHistorico { get; init; }
    }
}

namespace BankApp.Core.Models.Gateway
{
    public class ConsultaSaldoConta24X7Request
    {
        public string CodColigada { get; init; }
        public string CodAgencia { get; init; }
        public string NroConta { get; init; }
    }

    public class ConsultaSaldoConta24X7Response
    {
        public string GetNome { get; init; }
        public decimal GetSaldoTotal { get; init; }
        public decimal GetSaldoBloq { get; init; }
        public decimal GetLimite { get; init; }
        public decimal GetCpmf { get; init; }
        public decimal GetSaldoDisp { get; init; }
        public decimal GetValorBloq { get; init; }
        public string GetMensagemErro { get; init; }
        public int GetNroErro { get; init; }
    }
}

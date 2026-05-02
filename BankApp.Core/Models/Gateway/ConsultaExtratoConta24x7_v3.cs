namespace BankApp.Core.Models.Gateway
{
    public class ConsultaExtratoConta24x7_v3Request
    {
        public string CodColigada { get; init; }
        public string CodAgencia { get; init; }
        public string NroConta { get; init; }
        public string DataInicio { get; init; }
        public string DataFinal { get; init; }
        public int QtdDias { get; init; }
        public string TipoOrdenacao { get; init; }
        public string Classificacao { get; init; }
        public string Natureza { get; init; }
    }

    public class ConsultaExtratoConta24x7_v3Response
    {
        public string GetNome { get; init; }
        public decimal GetSaldoAnt { get; init; }
        public decimal GetSaldoAtu { get; init; }
        public decimal GetSaldoBloq { get; init; }
        public decimal GetLimite { get; init; }
        public decimal GetProvCPMF { get; init; }
        public decimal GetSaldoDisp { get; init; }
        public decimal GetValorBloqueado { get; init; }
        public string GetDataLancto { get; init; }
        public string GetCodHist { get; init; }
        public string GetDescHistorico { get; init; }
        public string GetNroDocto { get; init; }
        public string GetNatureza { get; init; }
        public decimal GetValorLcto { get; init; }
        public string GetCompHistorico { get; init; }
        public string GetCategoria { get; init; }
        public string GetCodAlinea { get; init; }
        public string GetAgenciaContraparte { get; init; }
        public string GetBancoContraparte { get; init; }
        public int GetCodErro { get; init; }
        public string GetContaContraparte { get; init; }
        public string GetCpfCnpjContraparte { get; init; }
        public string GetDataInclusao { get; init; }
        public string GetMensagemErro { get; init; }
        public string GetNomeAgencia { get; init; }
        public string GetNomeContraparte { get; init; }
        public decimal GetSaldoAntMovto { get; init; }
        public decimal GetSaldoAtuMovto { get; init; }
    }
}

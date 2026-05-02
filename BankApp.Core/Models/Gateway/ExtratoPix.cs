namespace BankApp.Core.Models.Gateway
{
    public class ExtratoPixRequest
    {
        public string CodIspb { get; init; }
        public string CodAgencia { get; init; }
        public string NroConta { get; init; }
        public int? QtdDias { get; init; }
        public string NroMovimento { get; init; }
        public string EndToEnd { get; init; }
        public string EndToEndOriginal { get; init; }
        public string OrigemMovimento { get; init; }
        public string DataDe { get; init; }
        public string DataAte { get; init; }
        public string DataPagamento { get; init; }
    }

    public class ExtratoPixResponse
    {
        public string GetCodIspb { get; init; }
        public string GetCodAgencia { get; init; }
        public string GetNroConta { get; init; }
        public string GetNroMovimento { get; init; }
        public string GetEndToEnd { get; init; }
        public string GetDataHora { get; init; }
        public string GetValor { get; init; }
        public string GetTipoChave { get; init; }
        public string GetChave { get; init; }
        public string GetNomePagador { get; init; }
        public string GetCpfCnpjPagador { get; init; }
        public string GetNomeFavorecido { get; init; }
        public string GetCpfCnpjFavorecido { get; init; }
        public string GetOrigemMovimento { get; init; }
        public string GetDataPagamento { get; init; }
        public string GetStatus { get; init; }
        public string GetDescricaoStatus { get; init; }
        public string GetTipoOperacao { get; init; }
        public string GetTipoLancamento { get; init; }
        public string GetCategoria { get; init; }
        public string GetDescricaoCategoria { get; init; }
        public string GetBancoContraparte { get; init; }
        public string GetAgenciaContraparte { get; init; }
        public string GetContaContraparte { get; init; }
        public string GetNomeContraparte { get; init; }
        public string GetCpfCnpjContraparte { get; init; }
        public string GetErro { get; init; }
        public string GetMensagemErro { get; init; }
    }
}

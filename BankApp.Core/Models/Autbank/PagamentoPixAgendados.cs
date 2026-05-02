namespace BankApp.Core.Models.Autbank
{
    public class PagamentoPixAgendadosRequest
    {
        public string CanalEntrada { get; init; }
        public string CodAgenciaPagador { get; init; }
        public string CpfCnpjRecebedor { get; init; }
        public string DataFinal { get; init; }
        public string DataInicial { get; init; }
        public string NroContaPagador { get; init; }
        public bool RecorrenteApenas { get; init; }
    }

    public class PagamentoPixAgendadosResponse
    {
        public string CampoLivre { get; init; }
        public string CanalEntrada { get; init; }
        public string ChaveEnderecamento { get; init; }
        public string CodAgenciaBeneficiario { get; init; }
        public string CodAgenciaPagador { get; init; }
        public string CodErro { get; init; }
        public string CodInstituicaoBeneficiario { get; init; }
        public string CodInstituicaoPagador { get; init; }
        public string CpfCnpjBeneficiario { get; init; }
        public string CpfCnpjIniciador { get; init; }
        public string CpfCnpjPagador { get; init; }
        public string DataCancelamento { get; init; }
        public string DataHoraRegistro { get; init; }
        public string DataPagamento { get; init; }
        public string DescricaoErro { get; init; }
        public string EndToEnd { get; init; }
        public string Erro { get; init; }
        public int? Id { get; init; }
        public string IdIdempotente { get; init; }
        public int? IdRecorrente { get; init; }
        public bool IsRecorrente { get; init; }
        public string NomeBeneficiario { get; init; }
        public string NomeInstituicaoBeneficiario { get; init; }
        public string NomePagador { get; init; }
        public string NroContaBeneficiario { get; init; }
        public string NroContaPagador { get; init; }
        public string OrigemMovimento { get; init; }
        public string ReferenciaInterna { get; init; }
        public string Status { get; init; }
        public string StatusOrdemPagamento { get; init; }
        public string TipoContaBeneficiario { get; init; }
        public string TipoContaPagador { get; init; }
        public decimal? ValorOperacao { get; init; }
    }
}

namespace BankApp.Core.Models.Gateway
{
    public class ListarValoresAgrupadosPorProdutoRequest
    {
        public string DataPosicao { get; init; }
        public string NumConta { get; init; }

    }

    public class ListarValoresAgrupadosPorProdutoResponse
    {
        public string GetProduto { get; init; }
        public decimal? GetValorAtualAgrupado { get; init; }
        public decimal? GetValorBloqAgrupado { get; init; }
        public decimal? GetValorLiqAgrupado { get; init; }
    }

    public class ListarValoresAgrupadosPorProdutoResponseError
    {
        public string Mensagem { get; init; }
    }
}

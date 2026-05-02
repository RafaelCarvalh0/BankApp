namespace BankApp.Core.Models.Gateway
{
    public class ListarCodClientePorCpfEContaUsuarioRequest
    {
        public string Cpf { get; set; }
        public string TipoPessoa { get; set; }
        public string NroConta { get; set; }
        public string ClientId { get; set; }
        public string Secret { get; set; }
    }

    public class ListarCodClientePorCpfEContaUsuarioResponse
    {
        public string GetCodCliente { get; set; }
        public string GetNomeCliente { get; set; }
        public string GetTipoCliente { get; set; }
        public string GetAprovador { get; set; }
        public string GetCpfCnpjCliente { get; set; }
    }
}

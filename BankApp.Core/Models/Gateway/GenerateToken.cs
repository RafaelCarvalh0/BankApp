namespace BankApp.Core.Models.Gateway
{
    public class GenerateTokenRequest
    {
        public string Grant_type { get; init; }
        public string CodCliente { get; init; }
        public string Cpf { get; init; }
        public string Senha { get; init; }
        public string Id { get; init; }
        public string Ip { get; init; }
        public int RemotePort { get; init; }
        public string Imei { get; init; }
        public int TamanhoTokenSms { get; init; }
        public string NroSerieAC { get; init; }
        public int IdMapa { get; init; }
        public string Client_Id { get; init; }
        public string Client_Secret { get; init; }
        public string Refresh_Token { get; init; }
    }

    public class GenerateTokenResponse
    {
        public string AccessToken { get; init; }
        public string TokenType { get; init; }
        public string Expiration { get; init; }
        public string SmsToken { get; init; }
        public int ExpiresIn { get; init; }
        public string RefreshToken { get; init; }
    }
}

namespace BankApp.Core.Models.Autbank
{
    public class DispositivoListarRequest
    {
        public string Status { get; init; }
        public string Tipo { get; init; }
    }

    public class DispositivoListarResponse
    {
        public string AlturaTela { get; init; }
        public string BrilhoTela { get; init; }
        public string Browser { get; init; }
        public string CodCliente { get; init; }
        public string Cpf { get; init; }
        public string DataExpiracao { get; init; }
        public string DataHoraAtualizacao { get; init; }
        public string DataRegistro { get; init; }
        public string DataUltimoPix { get; init; }
        public string DeviceId { get; init; }
        public string DispositivoRoot { get; init; }
        public string Hash { get; init; }
        public int? Id { get; init; }
        public string LarguraTela { get; init; }
        public int? Latitude { get; init; }
        public string Linguagem { get; init; }
        public int? Longitude { get; init; }
        public string NomeDispositivo { get; init; }
        public string Sistema { get; init; }
        public string Status { get; init; }
        public string TempoLigado { get; init; }
        public string Timezone { get; init; }
        public string TipoDispositivo { get; init; }
        public string VersaoSistema { get; init; }
    }
}

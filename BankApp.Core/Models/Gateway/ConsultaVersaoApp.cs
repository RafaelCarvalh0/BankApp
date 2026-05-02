namespace BankApp.Core.Models.Gateway
{
    public class ConsultaVersaoAppResponse
    {
        public string Versao { get; set; }
        public string DataLancamento { get; set; }
        public bool LiberarAcesso { get; set; }
        public string Mensagem { get; set; }
    }
}

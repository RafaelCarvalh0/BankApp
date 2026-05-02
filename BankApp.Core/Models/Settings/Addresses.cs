namespace BankApp.Core.Models.Settings
{
    public class Addresses
    {
        public MediatorAPIInfo MediatorAPI { get; set; }
        public GatewayAPIInfo GatewayAPI { get; set; }
    }

    public class MediatorAPIInfo
    {
        public string URL { get; set; }
    }

    public class GatewayAPIInfo
    {
        public string URL { get; set; }
        public string IDMOBILE { get; set; }
        public string SECRET { get; set; }
        public string PASSPHRASE { get; set; }
    }
}

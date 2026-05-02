namespace BankApp.Core.Models.Gateway
{
    public class ReivindicacaoConcluirRequest
    {
        public string ClaimId { get; init; }
        public string CodIspb { get; init; }
        public string CodUsuario { get; init; }
    }

    public class ReivindicacaoConcluirResponse
    {
        public ClaimDTO Claim { get; init; }
        public class ClaimDTO
        {
            public string Type { get; init; }
            public string Key { get; init; }
            public string KeyType { get; init; }
            public ClaimerAccountDTO ClaimerAccount { get; init; }
            public ClaimerDTO Claimer { get; init; }
            public string DonorParticipant { get; init; }
            public string Id { get; init; }
            public string Status { get; init; }
            public DateTime? CompletionPeriodEnd { get; init; }
            public DateTime ResolutionPeriodEnd { get; init; }
            public DateTime LastModified { get; init; }
            public string ConfirmReason { get; init; }
            public string CancelReason { get; init; }
            public string CancelledBy { get; init; }

            public class ClaimerAccountDTO
            {
                public string Participant { get; init; }
                public string Branch { get; init; }
                public string AccountNumber { get; init; }
                public string AccountType { get; init; }
                public string OpeningDate { get; init; }
            }

            public class ClaimerDTO
            {
                public string Type { get; init; }
                public string TaxIdNumber { get; init; }
                public string Name { get; init; }
                public string TradeName { get; init; }
            }
        }
    }
}

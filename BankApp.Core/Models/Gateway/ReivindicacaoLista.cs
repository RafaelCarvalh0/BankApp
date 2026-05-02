namespace BankApp.Core.Models.Gateway
{
    public class ReivindicacaoListaRequest
    {
        public bool? IsDonor { get; init; }
        public bool? IsClaimer { get; init; }
        public string[] ClaimStatus { get; init; }
        public string ClaimType { get; init; }
        public DateTime? ModifiedAfter { get; init; }
        public DateTime? ModifiedBefore { get; init; }
        public int? Limit { get; init; }
        public string CpfCnpj { get; init; }
        public string CodAgencia { get; init; }
        public string NroConta { get; init; }
        public string CodIspb { get; init; }
        public bool? IsClaimerPerson { get; init; }
        public string ClaimerParticipant { get; init; }
        public bool? IsDonorPerson { get; init; }
        public string DonorParticipant { get; init; }
        public bool? IncludeIndirectParticipants { get; init; }
        public string OrdenacaoOpeningDate { get; init; }
    }

    public class ReivindicacaoListaResponse
    {
        public string Type { get; init; }
        public string Key { get; init; }
        public string KeyType { get; init; }
        public ClaimerAccountDTO ClaimerAccount { get; init; }
        public ClaimerDTO Claimer { get; init; }
        public DonorAccountDTO DonorAccount { get; init; }
        public DonorDTO Donor { get; init; }
        public string Id { get; init; }
        public string Status { get; init; }
        public DateTime? CompletionPeriodEnd { get; init; }
        public DateTime? ResolutionPeriodEnd { get; init; }
        public DateTime? LastModified { get; init; }
        public DateTime? RecordDateGI { get; init; }
        public bool IsDonorParticipant { get; init; }
        public bool IsClaimerParticipant { get; init; }
        public bool IsDonorPerson { get; init; }
        public bool IsClaimerPerson { get; init; }
        public string ConfirmReason { get; init; }
        public string CancelReason { get; init; }
        public string CancelledBy { get; init; }
        public bool BlockedToFinalize { get; init; }
        public string CampoExtra { get; init; }

        public class ClaimerAccountDTO
        {
            public string Participant { get; init; }
            public string Branch { get; init; }
            public string AccountNumber { get; init; }
            public string AccountType { get; init; }
            public string OpeningDate { get; init; }
            public string ParticipantName { get; init; }
        }

        public class ClaimerDTO
        {
            public string Type { get; init; }
            public string TaxIdNumber { get; init; }
            public string Name { get; init; }
            public string TradeName { get; init; }
        }

        public class DonorAccountDTO
        {
            public string Participant { get; init; }
            public string Branch { get; init; }
            public string AccountNumber { get; init; }
            public string AccountType { get; init; }
            public string OpeningDate { get; init; }
            public string ParticipantName { get; init; }
        }

        public class DonorDTO
        {
            public string Type { get; init; }
            public string TaxIdNumber { get; init; }
            public string Name { get; init; }
            public string TradeName { get; init; }
        }
    }

    public class ReivindicacaoListaResponseError
    {
        public string Description { get; set; }
        public string Model { get; set; }
    }
}

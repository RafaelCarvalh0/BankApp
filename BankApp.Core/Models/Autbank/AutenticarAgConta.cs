namespace BankApp.Core.Models.Autbank
{
    public class AutenticarAgContaRequest
    {
        public string CodAgencia { get; set; }
        public int IdMapa { get; set; }
        public string NroConta { get; set; }
        public string Senha { get; set; }
        public string TipoPessoaLogin { get; set; }
        public string Token { get; set; }
        public string TokenAuth { get; set; }
        public string TransactionId { get; set; }
        public string Usuario { get; set; }
    }

    public class AutenticarAgContaResponse
    {
        public int Id { get; set; }
        public string AccessToken { get; set; }
        public bool AlterarSenhaLogin { get; set; }
        public bool AlterarSenhaMovimentacao { get; set; }
        public bool AlterarTotp { get; set; }
        public bool CadastroUsuarioSomenteMaster { get; set; }
        public string CodColigada { get; set; }
        public string CodIspb { get; set; }
        public string Cpf { get; set; }
        public bool ExibirPopUpCadastro { get; set; }
        public int ExpiresIn { get; set; }
        public string IdBanco { get; set; }
        public bool IsDuplaAssinatura { get; set; }
        public bool IsMaster { get; set; }
        public bool IsVinteQuatroPorSete { get; set; }
        public List<ListaFuncoesDTO> ListaFuncoes { get; set; }
        public class ListaFuncoesDTO
        {
            //public int CredentialId { get; set; }
            public string NomeFuncao { get; set; }
            public string NomeMenu { get; set; }
        }
        public int LoginId { get; set; }
        public bool MasterPodeEditarProprioCadastro { get; set; }
        public string Nome { get; set; }
        public string NomeBanco { get; set; }
        public string NomeCliente { get; set; }
        public int PeriodoMaximoConsultaExtrato { get; set; }
        public int QtdMaxApp { get; set; }
        public int QtdMaxBrowser { get; set; }
        public int QuantidadeDiasPopUpCadastro { get; set; }
        public string UltimoAcesso { get; set; }
        public decimal ValorAlcada { get; set; }
    }
}

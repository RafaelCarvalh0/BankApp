namespace BankApp.Core.Constants
{
    public static class Endpoints
    {
        public static class Gateway
        {
            // Token
            public const string GenerateToken = "api/Token/GenerateToken";

            // NetAdmin
            public const string GetContasUsuario = "NetAdmin/GetContasUsuario ";
            public const string ValidaToken = "api/NetAdmin/ValidaToken";
            public const string ValidaSenhaMovimento = "api/NetAdmin/ValidaSenhaMovimento";
            public const string TrocaSenha = "api/NetAdmin/TrocaSenha";

            // SQL
            public const string ConsultaVersaoApp = "api/SQL/ConsultaVersaoApp";
            public const string ListarCodClientePorCPFeContaUsuario = "api/SQL/ListarCodClientePorCPFeContaUsuario";
            public const string GravaLogAcessoAPI = "api/SQL/GravaLogAcessoAPI";
            public const string CadastrarIdDispositivoMovelFirebase = "api/SQL/CadastrarIdDispositivoMovelFirebase";
            public const string ConverteCodBarrasLinhaDigitavel = "api/SQL/ConverteCodBarrasLinhaDigitavel";
            public const string ConsultaAlcadaLimDiario = "api/SQL/ConsultaAlcadaLimDiario";
            public const string ConsultaHoraCorte = "api/SQL/ConsultaHoraCorte";
            public const string GerarEnviarTokenChave = "api/SQL/GerarEnviarTokenChave";
            public const string ValidarTokenChave = "api/SQL/ValidarTokenChave";
            public const string ProximoDiaUtil = "api/SQL/ProximoDiaUtil";

            // GI
            public const string ParticipantePix = "api/gi/operacao/participante_pix";
            public const string Limite = "api/gi/limite";
            public const string LimiteReduzir = "api/gi/limite/reduzir";
            public const string LimiteAumentar = "api/gi/limite/aumentar";
            public const string LimiteSolicitacoesAumento = "api/gi/limite/solicitacoes/aumento";
            public const string LimiteClienteSolicitacoesAumento = "api/gi/limite/cliente/solicitacoes/aumento";
            public const string Enderecamento = "api/gi/enderecamento";
            public const string EnderecamentoLista = "api/gi/enderecamento/cliente/lista";
            public const string EnderecamentoDict = "api/gi/enderecamento/dict";
            public const string QrCodeEstaticoImagemBase64 = "api/gi/qrcode/estatico/imagem_base_64";
            public const string QrCodeDinamicoVencimentoV2 = "api/gi/qrcode/dinamico/bank/vencimento/v2";
            public const string QrCodeProcessamento = "api/gi/qrcode/processamento";
            public const string ExtratoPix = "api/gi/operacao/extrato_pix";
            public const string Reivindicacao = "api/gi/reivindicacao";
            public const string ReivindicacaoLista = "api/gi/reivindicacao/lista";
            public const string ReivindicacaoConfirmar = "api/gi/reivindicacao/confirmar";
            public const string ReivindicacaoCancelar = "api/gi/reivindicacao/cancelar";
            public const string ReivindicacaoConcluir = "api/gi/reivindicacao/concluir";

            // EBank
            public const string ConsultaBancoAgencias = "api/EBank/ConsultaBancoAgencias";
            public const string CancelamentoTransfCCAgend1 = "api/EBank/CancelamentoTransfCCAgend1";
            public const string CancelamentoPagtoDebitoCC = "api/EBank/CancelamentoPagtoDebitoCC";
            public const string CancelamentoTransfCCDoc = "api/EBank/CancelamentoTransfCCDoc";
            public const string CancelaTEDAgend = "api/EBank/CancelaTEDAgend";
            public const string PagamentoTitulo = "api/EBank/PagamentoTitulo";
            public const string ConsultaSaldoConta24X7 = "api/EBank/ConsultaSaldoConta24X7";
            public const string ConsultaExtratoConta = "api/EBank/ConsultaExtratoConta";
            public const string ConsultaExtratoConta24x7_v3 = "api/EBank/ConsultaExtratoConta24x7_v3";
            public const string ConsultaContasTitular = "api/EBank/ConsultaContasTitular";
            public const string CadastraFavorecidoTransfCC = "api/EBank/CadastraFavorecidoTransfCC";
            public const string CadastraFavorecidoEBank_V4 = "api/EBank/CadastraFavorecidoEBank_V4";
            public const string ConsultaFinalidades = "api/EBank/ConsultaFinalidades";
            public const string ConsultaAgendamentosConta1 = "api/EBank/ConsultaAgendamentosConta1";
            public const string ConsultaFavorecidosEBank_V3 = "api/EBank/ConsultaFavorecidosEBank_V3";
            public const string ConsultaFavorecidosTransfCC = "api/EBank/ConsultaFavorecidosTransfCC";
            public const string ReciboOperacoes = "api/EBank/ReciboOperacoes";

            // Renda Fixa
            public const string ListarValoresAgrupadosPorProduto = "api/RendaFixa/ListarValoresAgrupadosPorProduto";
            public const string ListarPosicaoAplicacoesV2 = "api/RendaFixa/ListarPosicaoAplicacoesV2";

            // DDA
            public const string ListarTitulosPorSacEletronico = "api/DDA/ListarTitulosPorSacEletronico";
        }

        public static class Autbank
        {
            public const string Versao = "versao";

            // Protected
            public const string DispositivoListar = "protected/dispositivo/listar";
            public const string DispositivoExcluir = "protected/dispositivo/excluir";
            public const string DispositivoCadastrar = "protected/dispositivo/cadastrar";
            public const string ListarLimitesProduto = "protected/limites/listar-limites-produto";
            public const string VerificarPontoDeCorte = "protected/info/verificar-ponto-de-corte";
            public const string CancelarOperacaoAgendada = "protected/operacoes-bancarias/cancelar-operacao-agendada";
            public const string ConsultarTituloCIP = "protected/operacoes-bancarias/consultar-titulo-cip";
            public const string EfetuarPagamentoBoleto = "protected/operacoes-bancarias/efetuar-pagamento-boleto";
            public const string MovimentoPDF = "protected/pi/pagamento/movimento-pdf";
            public const string ConsultarMovimentoAgendadoPDF = "protected/pi/pagamento/agendados/consultar-movimento-agendado-pdf";
            public const string GerarComprovantePDF = "protected/comprovantes/gerar-comprovante-pdf";
            public const string ConsultarExtratoPDF = "protected/conta/consultar-extrato-pdf";
            public const string ConsultarEnderecamentoChave = "protected/pi/enderecamento/consultar-enderecamento-chave";
            public const string QrCodeDinamico = "protected/pi/qrcode/dinamico";
            public const string QrCodeDinamicoPDF = "protected/pi/qrcode/dinamico-pdf";
            public const string Pagamento = "protected/pi/pagamento";
            public const string PagamentoPixAgendados = "protected/pi/pagamento/agendados";
            public const string PagamentoDevolucao = "protected/pi/pagamento/devolucao";
            public const string RendaFixaDetalharTitulo = "protected/renda-fixa/detalhar-titulo";
            public const string RendaFixaResgatarAntecipadoAplicacao = "protected/renda-fixa/resgatar-antecipado-aplicacao";
            public const string RendaFixaSimularResgate = "protected/renda-fixa/simular-resgate";
            public const string RendaFixaListarLimitesOperacionais = "protected/renda-fixa/listar-limites-operacionais";
            public const string EfetuarTransferenciaDoc = "protected/operacoes-bancarias/efetuar-transferencia-doc";
            public const string EfetuarTransferenciaTed = "protected/operacoes-bancarias/efetuar-transferencia-ted";
            public const string EfetuarTransferenciaEntreContas = "protected/operacoes-bancarias/efetuar-transferencia-entre-contas";
            public const string Sair = "protected/sair";

            // Public
            public const string AutenticarAgConta = "public/autenticarAgConta";
        }
    }
}

using Newtonsoft.Json;

namespace BankApp.Tests.ViewModels.Authentication.Mocks
{
    internal static class AuthenticationData
    {
        public static TheoryData<Core.Models.Gateway.ConsultaVersaoAppResponse> ConsultaVersapApp => new TheoryData<Core.Models.Gateway.ConsultaVersaoAppResponse>
            {
                JsonConvert.DeserializeObject<Core.Models.Gateway.ConsultaVersaoAppResponse>(@"                       
                    {
                        ""Versao"": ""4.72.00"",
                        ""DataLancamento"": ""2023-05-30T00:00:00"",
                        ""LiberarAcesso"": true,
                        ""Mensagem"": ""Estamos em Manutenção!""
                    }
                ")

            };

        //public static TheoryData<Core.Models.Gateway.GenerateTokenResponse> GenerateToken => new TheoryData<Core.Models.Gateway.GenerateTokenResponse>
        //    {
        //        JsonConvert.DeserializeObject<Core.Models.Gateway.GenerateTokenResponse>(@"                                       
        //             {
        //                ""accessToken"": ""eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiQ2hpY28gUGluZ2EiLCJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9lbWFpbGFkZHJlc3MiOiJicnAuYXBwQGRhbnlzb2Z0Lm5ldCIsIkNvZENsaWVudGUiOiIwMDAwNTAwMDAiLCJDUEYiOiIwMzA5MzU4NDY5OCIsImlzQXBwTW9iaWxlIjoiVHJ1ZSIsIkNvbnRhcyI6Ilt7XCJDb2RBZ2VuY2lhXCI6XCIwMDAxOVwiLFwiTnJvQ29udGFcIjpcIjAwMTAwMDUwMDBcIn0se1wiQ29kQWdlbmNpYVwiOlwiMDAwMTlcIixcIk5yb0NvbnRhXCI6XCIwMDEwMDA2MDAxXCJ9XSIsIm5iZiI6MTc1ODMwMjg1MCwiZXhwIjoxNzU4MzA2NDUwLCJpc3MiOiJodHRwczovL2xvY2FsaG9zdDo0NDMyMS8iLCJhdWQiOiJodHRwczovL2xvY2FsaG9zdDo0NDMyMS8ifQ.jOcHgskfMptT9vIVe3xwO8pL9GTrArCu1AJIfmKlFa0"",
        //                ""tokenType"": ""Bearer"",
        //                ""expiration"": ""2025-09-19T15:27:30.82156-03:00"",
        //                ""smsToken"": ""202509190000025200"",
        //                ""expiresIn"": 3600,
        //                ""refreshToken"": ""7B7571D11620CD573B73A25A621B4798F983D34CD9BF1F48CF56845EDA9F72D5""
        //            }                 
        //        ")
        //    };

        public static TheoryData<List<Core.Models.Gateway.ListarCodClientePorCpfEContaUsuarioResponse>> ListarCodClientePorCpfEContaUsuario => new TheoryData<List<Core.Models.Gateway.ListarCodClientePorCpfEContaUsuarioResponse>>
            {
                JsonConvert.DeserializeObject<List<Core.Models.Gateway.ListarCodClientePorCpfEContaUsuarioResponse>>(@"                       
                    [
                        {
                          ""getCodCliente"": ""000050000"",
                          ""getNomeCliente"": ""TIAO"",
                          ""getTipoCliente"": ""F"",
                          ""getAprovador"": ""S"",
                          ""getCpfCnpjCliente"": ""03093584698"",
                        }
                    ]
                ")

            };

    }
}

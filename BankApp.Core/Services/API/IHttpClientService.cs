using BankApp.Core.Constants;
using BankApp.Core.Interfaces;
using BankApp.Core.Models.Autbank;
using BankApp.Core.Models.Gateway;
using BankApp.Core.Utils;
using BankApp.Core.Utils.Converters;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace BankApp.Core.Services.Configuration
{
    public interface IHttpClientService
    {
        /// <summary>
        /// Realiza a chamada de API para recursos primários do App e injeta no header o x-apiversion.
        /// </summary>
        /// <returns></returns>
        Task<ConsultaVersaoAppResponse> CallPrimaryServices();

        /// <summary>
        /// Realiza a chamada de APINB para o serviço de autenticação e injeta no header da APINB o bearer token.
        /// </summary>
        /// <param name="request">Parâmetro de entrada a ser utilizado na requisição</param>
        /// <returns>Retorna credenciais de autenticação</returns>
        Task<AutenticarAgContaResponse> CallAuthenticationAutbankService(AutenticarAgContaRequest request);


        /// <summary>
        /// Realiza a chamada de API Gateway para o serviço de autenticação e injeta no header da APIGTW o bearer token.
        /// </summary>
        /// <param name="request">Parâmetro de entrada a ser utilizado na requisição</param>
        /// <returns>Retorna credenciais de autenticação</returns>
        Task CallAuthenticationGatewayService(GenerateTokenRequest request);

        /// <summary>
        /// Realiza a chamada da API da Autbank para os servicos externos.
        /// </summary>
        /// <param name="endpoint">Endpoint da view a ser utilizado</param>
        /// <param name="requestType">Tipo de requisição (GET, POST, PUT, PATCH, DELETE)</param>
        /// <param name="request">Parâmetro de entrada a ser utilizado na requisição</param>
        /// <returns>Retorna o response em formato JSON</returns>
        Task<string> CallAutbankService(string endpoint, RequestType requestType, object request = null);

        /// <summary>
        /// Realiza a chamada da API Gateway para os servicos externos.
        /// </summary>
        /// <param name="endpoint">Endpoint da view a ser utilizado</param>
        /// <param name="requestType">Tipo de requisição (GET, POST, PUT, PATCH, DELETE)</param>
        /// <param name="request">Parâmetro de entrada a ser utilizado na requisição</param>
        /// <returns>Retorna o response em formato JSON</returns>
        Task<string> CallGatewayService(string endpoint, RequestType requestType, object request = null);
    }

    public class HttpClientService : IHttpClientService
    {
        //private readonly IOptions<Models.Settings.Addresses> _config;

        private readonly IAppResourcesService _mauiResources;
        private readonly HttpClient _AutApi;
        private readonly HttpClient _GtwApi;

        public HttpClientService(IAppResourcesService mauiResources, IOptions<Models.Settings.Addresses> config)
        {
            //_config = config;

            //CallPrimaryServices();
            _mauiResources = mauiResources;
            _AutApi = new HttpClient();
            _AutApi.BaseAddress = new Uri(config.Value.MediatorAPI.URL);
            _AutApi.DefaultRequestHeaders.Add("Accept", "application/json");

            _GtwApi = new HttpClient();
            _GtwApi.BaseAddress = new Uri(config.Value.GatewayAPI.URL);
            _GtwApi.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        public async Task<ConsultaVersaoAppResponse> CallPrimaryServices()
        {
            try
            {
                #region Mediator API    

                _AutApi.DefaultRequestHeaders.Clear();
                //_AutApi.DefaultRequestHeaders.Remove("x-apiversion");

                // Chamada para a API Autbank para obter a versão da API
                HttpResponseMessage versaoNb = await _AutApi.SendAsync(new HttpRequestMessage(HttpMethod.Get, Endpoints.Autbank.Versao));
                var responseNb = await versaoNb.Content.ReadAsStringAsync();

                if (!versaoNb.IsSuccessStatusCode)
                    throw new Exception(responseNb);

                var version = JsonConvert.DeserializeObject(responseNb);

                _AutApi.DefaultRequestHeaders.Add("x-apiversion", version.ToString());

                #endregion

                #region Gateway API 

                // Chamada para a API Gateway para obter a versão do aplicativo instalado
                HttpResponseMessage versaoGtw = await _GtwApi.SendAsync(new HttpRequestMessage(HttpMethod.Post, $"{Endpoints.Gateway.ConsultaVersaoApp}?AppType=F"));
                var responseGtw = await versaoGtw.Content.ReadAsStringAsync();

                if (!versaoGtw.IsSuccessStatusCode)
                    throw new Exception(responseGtw);

                ConsultaVersaoAppResponse versionGtw = JsonConvert.DeserializeObject<ConsultaVersaoAppResponse>(responseGtw);
                return versionGtw;

                #endregion
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<AutenticarAgContaResponse> CallAuthenticationAutbankService(AutenticarAgContaRequest request)
        {
            try
            {
                var requestJson = JsonConvert.SerializeObject(request, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver()/*, StringEscapeHandling = StringEscapeHandling.Default*/ });

                HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Post, "public/autenticarAgConta")
                {
                    Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
                };

                HttpResponseMessage response = await _AutApi.SendAsync(requestMessage);
                string content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    using (var doc = JsonDocument.Parse(content))
                        throw new Exception(doc.RootElement.TryGetProperty("message", out var msg) ? msg.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));
                }

                AutenticarAgContaResponse credential = JsonConvert.DeserializeObject<AutenticarAgContaResponse>(content);
                _AutApi.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", credential.AccessToken);
                //_GtwApi.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", credential.AccessToken);

                return credential;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task CallAuthenticationGatewayService(GenerateTokenRequest request)
        {
            try
            {
                var requestJson = JsonConvert.SerializeObject(request, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver()/*, StringEscapeHandling = StringEscapeHandling.Default*/ });

                HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Post, "api/Token/GenerateToken")
                {
                    Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
                };

                HttpResponseMessage response = await _GtwApi.SendAsync(requestMessage);
                string content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    using (var doc = JsonDocument.Parse(content))
                        throw new Exception(doc.RootElement.TryGetProperty("menssagem", out var msg) ? msg.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));
                }

                GenerateTokenResponse credential = JsonConvert.DeserializeObject<GenerateTokenResponse>(content);
                _GtwApi.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", credential.AccessToken);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<string> CallAutbankService(string endpoint, RequestType requestType, object request = null)
        {
            try
            {
                HttpRequestMessage requestMessage = requestType switch
                {
                    RequestType.GET => new HttpRequestMessage(HttpMethod.Get, endpoint),
                    RequestType.POST => new HttpRequestMessage(HttpMethod.Post, endpoint),
                    RequestType.PUT => new HttpRequestMessage(HttpMethod.Put, endpoint),
                    RequestType.PATCH => new HttpRequestMessage(HttpMethod.Patch, endpoint),
                    RequestType.DELETE => new HttpRequestMessage(HttpMethod.Delete, endpoint),
                    _ => throw new NotImplementedException()
                };

                if (request is not null)
                {
                    var json = System.Text.Json.JsonSerializer.Serialize(request, new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                    requestMessage.Content = new StringContent(json, Encoding.UTF8, "application/json");
                }

                //using (JsonDocument jd = JsonDocument.Parse(content))
                //{
                //    if (jd.RootElement.TryGetProperty("message", out JsonElement msg))
                //    {
                //        await _mauiResources.ShowAlertAsync($"⚠️ Houve um erro: ", msg.ToString(), "OK");
                //    }
                //}

                HttpResponseMessage response = await _AutApi.SendAsync(requestMessage);

                var content = await response.Content.ReadAsStringAsync();

                switch (Convert.ToInt32(response.StatusCode))
                {
                    case 200:
                        return Converter.NormalizeApiResponse(content, statusCode: 200); // OK

                    case 201 or 204:
                        return null; // Recurso criado com sucesso ou sem conteúdo de retorno.

                    case 400:
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("message", out JsonElement msg400) ? msg400.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));  // Lançamento de erro de uma requisição mal-formada (bad request)

                    case 401:
                        await _mauiResources.ShowAlertAsync($"Acesso expirado", "Será necessário refazer o login", "OK");
                        await _mauiResources.PopToRootAsync();
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("message", out JsonElement msg401) ? msg401.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));// Lançamento de excessão por falta de autenticação
                        break;

                    case 403:
                        await _mauiResources.ShowAlertAsync($"Acesso expirado", "Será necessário refazer o login", "OK");
                        await _mauiResources.PopToRootAsync();
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("message", out JsonElement msg403) ? msg403.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}")); // Lançamento de excessão por falta de permissão (unauthorized)
                        break;

                    case 404:
                        return Converter.NormalizeApiResponse(content, statusCode: 404);
                    //TRATAMENTO PARA ROTA NÃO ENCONTRADA                                                           // TRATAMENTO PARA OBJETO VAZIO "{ }" OU "[]"                 // TRATAMENTO PARA OBJETO RETORNADO COMO UM 404 CASO PRECISAR RETORNAR A PRÓPRIA MSG.
                    //throw string.IsNullOrWhiteSpace(content) ? new Exception("Recurso não encontrado, verifique a rota!") : Converter.IsEmptyObject(content) ? new ObjectNotFoundException("Não há informações de retorno.", string.Empty) : new ObjectNotFoundException(string.Empty, content);
                    //throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("message", out JsonElement msg404) ? msg404.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));

                    case 405:
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("message", out JsonElement msg405) ? msg405.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}")); //Method not allowed

                    case 412:
                        return Converter.NormalizeApiResponse(content, statusCode: 412);

                    case 500:
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("message", out JsonElement msg500) ? msg500.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}")); // Lançamento de excessão por erro interno do servidor

                    default:
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("message", out JsonElement defaultMsg) ? defaultMsg.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<string> CallGatewayService(string endpoint, RequestType requestType, object request = null)
        {
            try
            {
                HttpRequestMessage requestMessage = requestType switch
                {
                    RequestType.GET => new HttpRequestMessage(HttpMethod.Get, endpoint),
                    RequestType.POST => new HttpRequestMessage(HttpMethod.Post, endpoint),
                    RequestType.PUT => new HttpRequestMessage(HttpMethod.Put, endpoint),
                    RequestType.PATCH => new HttpRequestMessage(HttpMethod.Patch, endpoint),
                    RequestType.DELETE => new HttpRequestMessage(HttpMethod.Delete, endpoint),
                    _ => throw new NotImplementedException()
                };

                if (request is not null)
                {
                    var json = System.Text.Json.JsonSerializer.Serialize(request, new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
                    requestMessage.Content = new StringContent(json, Encoding.UTF8, "application/json");
                }

                HttpResponseMessage response = await _GtwApi.SendAsync(requestMessage);

                var content = await response.Content.ReadAsStringAsync();

                switch (Convert.ToInt32(response.StatusCode))
                {
                    case 200:
                        return Converter.NormalizeApiResponse(content, statusCode: 200); // OK

                    case 201 or 204:
                        return null; // Recurso criado com sucesso ou sem conteúdo de retorno.

                    case 400:
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("mensagem", out JsonElement msg400) ? msg400.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));  // Lançamento de erro de uma requisição mal-formada (bad request)

                    case 401:
                        await _mauiResources.ShowAlertAsync($"Acesso expirado", "Será necessário refazer o login", "OK");
                        await _mauiResources.PopToRootAsync();
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("mensagem", out JsonElement msg401) ? msg401.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));  // Lançamento de excessão por falta de autenticação
                        break;

                    case 403:
                        await _mauiResources.ShowAlertAsync($"Acesso expirado", "Será necessário refazer o login", "OK");
                        await _mauiResources.PopToRootAsync();
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("mensagem", out JsonElement msg403) ? msg403.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}")); // Lançamento de excessão por falta de permissão (unauthorized)
                        break;

                    case 404:
                        return Converter.NormalizeApiResponse(content, statusCode: 404);
                    //TRATAMENTO PARA ROTA NÃO ENCONTRADA                                                           // TRATAMENTO PARA OBJETO VAZIO "{ }" OU "[]"                 // TRATAMENTO PARA OBJETO RETORNADO COMO UM 404
                    //throw string.IsNullOrWhiteSpace(content) ? new Exception("Recurso não encontrado, verifique a rota!") : Converter.IsEmptyObject(content) ? new ObjectNotFoundException("Retorno com lista ou objeto vazio.", string.Empty) : new ObjectNotFoundException(string.Empty, content);
                    //throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("mensagem", out JsonElement msg404) ? msg404.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));

                    case 405:
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("mensagem", out JsonElement msg405) ? msg405.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}")); //Method not allowed

                    case 412:
                        return Converter.NormalizeApiResponse(content, statusCode: 412);

                    case 500:
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("mensagem", out JsonElement msg500) ? msg500.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}")); // Lançamento de excessão por erro interno do servidor

                    default:
                        throw new Exception(JsonDocument.Parse(content.ToLower()).RootElement.TryGetProperty("mensagem", out JsonElement defaultMsg) ? defaultMsg.ToString() ?? throw new Exception($"{content}") : throw new Exception($"{content}"));
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

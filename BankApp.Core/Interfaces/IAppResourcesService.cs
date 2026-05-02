namespace BankApp.Core.Interfaces
{
    public interface IAppResourcesService
    {
        #region Connectivity

        /// <summary>
        /// Retorna um valor booleano indicando se a conectividade de rede está disponível.
        /// </summary>
        /// <returns>Um <see cref="bool"/> que representa uma operação booleana.</returns>
        bool IsConnected { get; }

        #endregion

        #region Modal/Alerts

        /// <summary>
        /// Exibe um alerta modal na interface do usuário com um botão de cancelamento.
        /// </summary>
        /// <param name="title">Título do alerta.</param>
        /// <param name="message">Mensagem a ser exibida.</param>
        /// <param name="cancel">Texto do botão de cancelamento.</param>
        /// <returns>Uma <see cref="Task"/> que representa a operação assíncrona.</returns>
        Task ShowAlertAsync(string title, string message, string cancel);

        /// <summary>
        /// Exibe um alerta modal personalizado na interface do usuário com um botão de cancelamento.
        /// </summary>
        /// <param name="title">Título do modal.</param>
        /// <param name="message">Pergunta a ser exibida.</param>
        /// <param name="ok">Texto do botão de cancelamento.</param>
        /// <param name="cancel">Texto do botão de cancelamento.</param>
        /// <returns>Uma <see cref="bool"/> que representa uma operação booleana.</returns>
        Task<bool> ShowConfirmationModalAsync(string title, string message, string ok, string cancel);

        #endregion

        #region Navigation

        /// <summary>
        /// Realiza a busca da rota atual no shell.
        /// </summary>
        /// <returns>Uma <see cref="Task"/> que representa a operação assíncrona.</returns>
        Task<string?> GetInfoCurrentRouteAsync();

        /// <summary>
        /// Realiza uma navegação usando o Shell do .NET MAUI para uma rota especificada,
        /// com suporte a parâmetros e animação.
        /// </summary>
        /// <param name="route">Rota para navegação no Shell (ex: "//login", "details?id=5").</param>
        /// <param name="parameters">Dicionário opcional de parâmetros a serem passados para a rota.</param>
        /// <param name="animate">Indica se a navegação deve ser animada.</param>
        /// <returns>Uma <see cref="Task"/> que representa a operação assíncrona.</returns>
        Task NavigateToAsync(string route, bool animate = true, Dictionary<string, object> parameters = null);


        /// <summary>
        /// Realiza para a página raiz da pilha de navegação do Shell do .NET MAUI,
        /// </summary>
        /// <returns>Uma <see cref="Task"/> que representa a operação assíncrona.</returns>
        Task PopToRootAsync();

        #endregion

        #region SecureStorage

        /// <summary>
        /// Realiza uma inclusão no Secure storage através de chave e valor.
        /// </summary>
        /// <param name="key">Chave do valor a ser armazenado no SecureStorage.</param>
        /// <param name="value">Valor a ser armazenado na chave do secureStorage.</param>
        /// <returns>Uma <see cref="Task"/> que representa a operação assíncrona.</returns>
        Task SetSecureStorageAsync(string key, object value);

        /// <summary>
        /// Realiza a busca no Secure storage através da chave.
        /// </summary>
        /// <param name="key">Chave a ser pesquisada no SecureStorage.</param>
        /// <returns>Uma <see cref="Task"/> que representa a operação assíncrona.</returns>
        Task<string> GetSecureStorageAsync(string key);

        /// <summary>
        /// Remove a propriedade do Secure storage através da chave.
        /// </summary>
        /// <param name="key">Chave a ser pesquisada no SecureStorage.</param>
        /// <returns>Um <see cref="void"/> que representa a operação sem retorno.</returns>
        void RemoveSecureStorage(string key);

        /// <summary>
        /// Limpa todo o Secure storage.
        /// </summary>
        /// <returns>Um <see cref="void"/> que representa a operação sem retorno.</returns>
        void RemoveAllSecureStorage();

        #endregion

        #region Preferences

        /// <summary>
        /// Realiza uma inclusão no Preference através de chave e valor.
        /// </summary>
        /// <param name="key">Chave do valor a ser armazenado no Preferences.</param>
        /// <param name="value">Valor a ser armazenado na chave do Preferences.</param>
        /// <returns>Um <see cref="void"/> que representa a operação sem retorno.</returns>
        void SetPreference(string key, object value);

        /// <summary>
        /// Realiza a busca de Preference através da chave.
        /// </summary>
        /// <param name="key">Chave a ser pesquisada no Preference.</param>
        /// <returns>Uma <see cref="Task"/> que representa a operação assíncrona.</returns>
        Task<string> GetPreferenceAsync(string key, string defaultValue = default);

        /// <summary>
        /// Remove a propriedade do Preference através da chave.
        /// </summary>
        /// <param name="key">Chave a ser pesquisada no Preference.</param>
        /// <returns>Um <see cref="void"/> que representa a operação sem retorno.</returns>
        void RemovePreference(string key);

        /// <summary>
        /// Limpa todo os Preferences.
        /// </summary>
        /// <returns>Um <see cref="void"/> que representa a operação sem retorno.</returns>
        void RemoveAllPreferences();

        #endregion

        #region DeviceInfo

        /// <summary>
        /// Realiza a chamada para o link de atualização da plataforma atual.
        /// </summary>
        /// <returns>Uma <see cref="Task"/> que representa uma operação assíncrona.</returns>
        Task PlatformUpdate();

        /// <summary>
        /// Busca a versão do aplicativo instalado.
        /// </summary>
        /// <returns>Uma <see cref="string"/> que representa uma operação com retorno no formato texto.</returns>
        string GetVersion();

        /// <summary>
        /// Busca o número de compilação do aplicativo.
        /// </summary>
        /// <returns>Uma <see cref="string"/> que representa uma operação com retorno no formato texto.</returns>
        string GetBuildNumber();

        #endregion
    }
}

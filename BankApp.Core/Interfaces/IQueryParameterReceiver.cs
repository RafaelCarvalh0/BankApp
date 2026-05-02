namespace BankApp.Core.Interfaces
{
    public interface IQueryParameterReceiver
    {
        /// <summary>
        /// Método para receber parâmetros de consulta (query parameters) passados na navegação.
        /// </summary>
        /// <param name="query"></param>
        void ApplyQueryAttributes(IDictionary<string, object> query);
    }
}

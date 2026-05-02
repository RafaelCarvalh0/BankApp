namespace BankApp.Core.Utils
{
    public class StepControl
    {
        /// <summary>
        /// Função criada apenas para controlar o passo de uma etapa e aumentar o nivel de cryptografia ao salvar o passo no SecureStorage.
        /// Pois estamos cryptografando um método todo no SecureStorage, e não somente um valor booleano.
        /// </summary>
        /// <returns></returns>
        public static bool SetStepAsCompleted() => true;
    }
}

namespace BankApp.Core.Utils
{
    public class ObjectNotFoundException : System.Exception
    {
        public string JsonResponse { get; }

        public ObjectNotFoundException() : base() { }

        public ObjectNotFoundException(string message) : base(message) { }

        public ObjectNotFoundException(string message, System.Exception innerException) : base(message, innerException) { }

        public ObjectNotFoundException(string message, string jsonResponse) : base(message)
        {
            JsonResponse = jsonResponse;
        }

        public override string ToString()
        {
            return $"{base.ToString()} - JSON Response: {JsonResponse}";
        }
    }
}

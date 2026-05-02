namespace BankApp.Constants
{
    public static class Routes
    {
        public const string Login = "//auth/login";
        public const string Token = "token";
        public const string Main = "//main";

        public const string PixExtract = "pix-extract";

        public const string PixKey = "pix-key";
        public const string PixKeyDetail = "pix-key-detail";
        public const string PixKeyRegister = "pix-key-register";
        //public class RoutePath
        //{
        //    public string Route { get; set; }
        //    public string RelativePath { get; set; }
        //}

        //public static RoutePath Token = new RoutePath
        //{
        //    Route = "login/token",
        //    RelativePath = "token" 
        //};

        //public static RoutePath Title = new RoutePath
        //{
        //    Route = "login/token/title", // Especificando a rota pai, não gera conflitos de rotas com o mesmo nome (Para registro no Shell Routing.RegisterRoute())
        //    RelativePath = "title" // Caminho relativo de navegação partindo da rota que estou Ex: TituloLista => TituloDetalhe (Para navegagação com GoToAsyn())
        //};

        //public static RoutePath TitleDetails = new RoutePath
        //{
        //    Route = "login/token/title/details",
        //    RelativePath = "detail" 
        //};

        //public static RoutePath TitleConfirmation = new RoutePath
        //{
        //    Route = "login/token/title/details/confirmation",
        //    RelativePath = "confirmation" 
        //};
    }
}

using BankApp.Core.Interfaces;
using BankApp.Core.Models.Settings;
using BankApp.Core.Services.Configuration;
using BankApp.Core.ViewModels;
using BankApp.Core.ViewModels.Pix;
using BankApp.Core.ViewModels.Pix.Key;
using BankApp.Views.App;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.LifecycleEvents;
using Plugin.Maui.Biometric;
using System.Reflection;
using UraniumUI;

namespace BankApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseUraniumUI()
                .UseUraniumUIMaterial()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Roboto-Regular.ttf", "RobotoRegular");
                });

            builder.Services.AddCommunityToolkitDialogs();

            builder.AddAppSettings();
            builder.AddDependencyInjection();
            builder.AddConditionalCompilation();

            return builder.Build();
        }

        private static void AddAppSettings(this MauiAppBuilder builder)
        {
            // É Necessario setar nas properties do projeto o arquivo appsettings.json como "Embedded Resource"
            // Para isso, clique com o botão direito no arquivo appsettings.json e vá em Properties
            // No campo "Build Action" selecione "Embedded Resource"
            // e em copy to output directory, selecione "Copy Always"
            var assembly = Assembly.GetExecutingAssembly();
            using Stream stream = assembly.GetManifestResourceStream("BankApp.appsettings.json") ?? throw new InvalidOperationException("Parâmetro de configuração não mapeado");

            if (stream is not null)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .AddJsonStream(stream)
                    .Build();

                builder.Configuration.AddConfiguration(configuration);
            }
        }

        /// <summary>
        /// Configuração das dependências do projeto
        /// [DI] Injeção de dependência
        /// [IoC] Inversão de controle via container de serviços
        /// [Cross-layer DI] Interfaces e implementações cruzadas entre projetos distintos
        /// </summary>
        private static void AddDependencyInjection(this MauiAppBuilder builder)
        {
            // Serviço de autenticação biométrica
            builder.Services.AddSingleton<IBiometric>(BiometricAuthenticationService.Default);

            #region 1: [DI] (BankApp.Core)

            builder.Services.Configure<Addresses>(options =>
            {
                builder.Configuration.GetSection("Addresses").Bind(options);
            });

            // Singleton por ter apenas um usuário logado por vez!
            builder.Services.AddSingleton<IHttpClientService, HttpClientService>();

            // ViewModels
            builder.Services.AddTransient<AppShellViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<TokenViewModel>();
            builder.Services.AddTransient<MainViewModel>();

            builder.Services.AddTransient<PixExtractTabViewModel>();
            builder.Services.AddTransient<PixKeyTabViewModel>();
            builder.Services.AddTransient<PixKeyDetailViewModel>();

            #endregion

            #region 2: [IoC] Cross-Layer(UI Components)  (BankApp -> BankApp.Core)

            builder.Services.AddSingleton<IAppResourcesService, BankApp.PlatformServices.AppResourcesService>();

            #endregion
        }

        private static void AddConditionalCompilation(this MauiAppBuilder builder)
        {
#if DEBUG
            builder.Logging.AddDebug();
#endif

            // TODO - Válidar o funcionamento.
            // Seta uma imagem branca por cima da tela, omitindo o conteúdo da tela anterior quando o app entra em background
            // Então se tentar ser pego em memória, não será possível ver o conteúdo da tela.
            builder.ConfigureLifecycleEvents(events =>
            {
#if ANDROID
                events.AddAndroid(android => android
                    .OnStop(activity => AppLifecycleEvents.TriggerBackground())
                    .OnResume(activity => AppLifecycleEvents.TriggerForeground())
                );
#elif IOS
                events.AddiOS(ios => ios
                    .OnResignActivation(app => AppLifecycleEvents.TriggerBackground())
                    .OnActivated(app => AppLifecycleEvents.TriggerForeground())
                );
#endif
            });

            builder.ConfigureMauiHandlers(handlers =>
            {
#if ANDROID

                ButtonHandler.Mapper.AppendToMapping("RemoveNativeBorder", (handler, view) =>
                {
                    var button = handler.PlatformView;

                    // Remove fundo nativo do botão (shape drawable padrão)
                    button.Background = new Android.Graphics.Drawables.ColorDrawable(Android.Graphics.Color.Transparent);

                    // Remove ripple, sombra e elevação
                    button.StateListAnimator = null;
                    button.Elevation = 0;

                    // Remove paddings padrão
                    button.SetPadding(0, 0, 0, 0);
                });
#endif

#if IOS
                ButtonHandler.Mapper.AppendToMapping("RemoveNativeBorder", (handler, view) =>
                {
                    if (handler.PlatformView is UIKit.UIButton nativeButton)
                    {
                        nativeButton.Layer.BorderWidth = 0;
                        nativeButton.Layer.BorderColor = UIKit.UIColor.Clear.CGColor;
                        nativeButton.Layer.ShadowOpacity = 0;
                        nativeButton.ClipsToBounds = true;
                    }
                });
#endif
            });

        }
    }
}

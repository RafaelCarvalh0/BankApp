using Foundation;
using UIKit;

namespace BankApp
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        public override bool FinishedLaunching(UIApplication app, NSDictionary options)
        {
            // Adiciona tela preta no multitarefa (App Switcher)
            NSNotificationCenter.DefaultCenter.AddObserver(UIApplication.WillResignActiveNotification, _ =>
            {
                var window = UIApplication.SharedApplication.KeyWindow;
                if (window == null)
                    return;

                var overlay = new UIView(window.Frame)
                {
                    BackgroundColor = UIColor.White, // ou UIColor.Black
                    Tag = 9999
                };

                window.AddSubview(overlay);
                window.BringSubviewToFront(overlay);
            });

            // Remove o overlay ao voltar para o app
            NSNotificationCenter.DefaultCenter.AddObserver(UIApplication.DidBecomeActiveNotification, _ =>
            {
                var window = UIApplication.SharedApplication.KeyWindow;
                var overlay = window?.ViewWithTag(9999);
                overlay?.RemoveFromSuperview();
            });

            return base.FinishedLaunching(app, options);
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Views.App
{
    // Esta classe é responsável por gerenciar eventos de ciclo de vida do aplicativo,
    // como quando o aplicativo entra em segundo plano ou volta para o primeiro plano.
    // Aplica um overlay (BoxView) quando o aplicativo entra em segundo plano

    public class AppLifecycleEvents : ContentPage
    {
        private Grid _rootGrid;
        private BoxView? _overlay;

        public static event Action? OnBackground;
        public static event Action? OnForeground;

        public AppLifecycleEvents()
        {
            _rootGrid = new Grid();
            base.Content = _rootGrid;

            AppLifecycleEvents.OnBackground += ShowOverlay;
            AppLifecycleEvents.OnForeground += HideOverlay;

        }

        public static void TriggerBackground() => OnBackground?.Invoke();
        public static void TriggerForeground() => OnForeground?.Invoke();

        public new View Content
        {
            get => (View)(_rootGrid.Children.Count > 0 ? _rootGrid.Children[0] : null);
            set
            {
                _rootGrid.Children.Clear();
                if (value != null)
                    _rootGrid.Children.Add(value);
            }
        }

        private void ShowOverlay()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (_overlay == null)
                {
                    _overlay = new BoxView
                    {
                        BackgroundColor = Colors.White,
                        Opacity = 1,
                        InputTransparent = false
                    };

                    _rootGrid.Children.Add(_overlay);
                }
            });
        }

        private  void HideOverlay()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (_overlay != null)
                {
                    _rootGrid.Children.Remove(_overlay);
                    _overlay = null;
                }
            });
        }
    }
}

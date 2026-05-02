using BankApp.Core.Interfaces;
using BankApp.Views;
using Microsoft.Maui.Controls;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UraniumUI.Dialogs;

namespace BankApp.PlatformServices
{
    public class AppResourcesService : IAppResourcesService
    {
        private readonly IDialogService _dialogs;
        public AppResourcesService(IDialogService dialogs)
        {
            _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs), "O serviço de diálogos não pode ser nulo.");
        }

        #region Connectivity

        public bool IsConnected => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

        #endregion

        #region Modal/Alerts

        public Task ShowAlertAsync(string title, string message, string cancel)
        {
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (mainPage is not null)
                return mainPage.DisplayAlert(title, message, cancel);

            return Task.CompletedTask;
        }

        public Task<bool> ShowConfirmationModalAsync(string title, string message, string ok, string cancel)
        {
            var currentRoute = Shell.Current.CurrentItem?.CurrentItem?.CurrentItem?.Route;
            var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;

            if (mainPage is not null)
                return mainPage.DisplayAlert(title, message, ok, cancel);

            return Task.FromResult(false);
        }

        #endregion

        #region Navigation

        public Task<string?> GetInfoCurrentRouteAsync()
        {
            try
            {
                // Se quiser pegar a rota registrada no Shell:
                var shellItem = Shell.Current.CurrentItem?.CurrentItem as ShellSection;
                var shellContent = shellItem?.CurrentItem as ShellContent;
                var currentRoute = shellContent?.Route ?? null;

                return Task.FromResult(currentRoute);
            }
            catch (Exception)
            {
                throw;
            }       
        }

        public Task NavigateToAsync(string route, bool animate = true, Dictionary<string, object>? parameters = null)
        {
            try
            {
                if (Shell.Current is not null)
                    return Shell.Current.GoToAsync(route, animate, parameters ?? new());

                return Task.CompletedTask;
            }
            catch (Exception)
            {
                throw;
            }

        }

        public async Task PopToRootAsync()
        {
            try
            {
                //Preferences.Clear();
                SecureStorage.RemoveAll();

                Application.Current.Windows.First().Page = new AppShell();
                //App.Current.MainPage = new AppShell();

                await Shell.Current.Navigation.PopToRootAsync();

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region SecureStorage

        public async Task SetSecureStorageAsync(string key, object value)
        {
            try
            {
                if (string.IsNullOrEmpty(key) || value is null)
                    throw new ArgumentException("Chave ou valor não pode ser nulo ou vazio.");

                // Serialize the value to a string if it's not already a string
                string json = JsonConvert.SerializeObject(value);

                await SecureStorage.SetAsync(key, json);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task<string?> GetSecureStorageAsync(string key)
        {
            try
            {
                if (string.IsNullOrEmpty(key))
                    throw new ArgumentException("Chave não pode ser nula ou vazia.");

                string? value = await SecureStorage.GetAsync(key);

                return value;
            }
            catch (Exception)
            {
                throw;
            }

        }

        public void RemoveSecureStorage(string key)
        {
            try
            {
                if (string.IsNullOrEmpty(key))
                    throw new ArgumentException("Chave não pode ser nula ou vazia.");

                SecureStorage.Remove(key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void RemoveAllSecureStorage()
        {
            try
            {
                SecureStorage.RemoveAll();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Preferences

        public void SetPreference(string key, object value)
        {
            try
            {
                if (string.IsNullOrEmpty(key) || value is null)
                    throw new ArgumentException("Chave ou valor não pode ser nulo ou vazio.");

                Preferences.Set(key, JsonConvert.SerializeObject(value));
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Task<string?> GetPreferenceAsync(string key, string defaultValue = default)
        {
            try
            {
                if (string.IsNullOrEmpty(key))
                    throw new ArgumentException("Chave não pode ser nula ou vazia.");

                string value = Preferences.Get(key, defaultValue);

                return Task.FromResult(value);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void RemovePreference(string key)
        {
            try
            {
                if (string.IsNullOrEmpty(key))
                    throw new ArgumentException("Chave não pode ser nula ou vazia.");

                Preferences.Remove(key);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void RemoveAllPreferences()
        {
            try
            {
                Preferences.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region DeviceInfo

        public async Task PlatformUpdate()
        {
            try
            {
                if (DeviceInfo.Current.Platform == DevicePlatform.Android)
                {
                    await Launcher.OpenAsync("market://details?id=br.com.bank.app");
                }
                else if (DeviceInfo.Current.Platform == DevicePlatform.iOS)
                {
                    await Launcher.OpenAsync("https://apps.apple.com/br/app/bank/id1334378204?l=en");
                }
                else
                {
                    //await Launcher.OpenAsync("https://www.seusite.com/download");
                }
            }
            catch (Exception)
            {
                throw;
            }      
        }

        public string GetVersion() => AppInfo.Current.VersionString;

        public string GetBuildNumber() => AppInfo.Current.BuildString;

        #endregion
    }
}

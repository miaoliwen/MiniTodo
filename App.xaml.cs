using System;
using System.Windows;
using System.Windows.Threading;
using MiniTodo.Services;
using MiniTodo.Views;

namespace MiniTodo
{
    public partial class App : Application
    {
        private SingleInstanceService _singleInstanceService;
        private SettingsService _settingsService;
        private TodoService _todoService;
        private AutostartService _autostartService;
        private GlobalHotkeyService _globalHotkeyService;
        private TrayIconService _trayIconService;
        private CardHostWindow _cardHostWindow;
        private bool _isExiting;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            DispatcherUnhandledException += OnDispatcherUnhandledException;

            _singleInstanceService = new SingleInstanceService();
            if (!_singleInstanceService.TryAcquire())
            {
                Shutdown();
                return;
            }

            _settingsService = new SettingsService();
            _todoService = new TodoService();
            _autostartService = new AutostartService();

            _singleInstanceService.CommandReceived += OnCommandReceived;

            _cardHostWindow = new CardHostWindow(_todoService, _settingsService);

            _globalHotkeyService = new GlobalHotkeyService();
            _globalHotkeyService.HotkeyPressed += OnHotkeyPressed;
            _globalHotkeyService.Initialize();

            _trayIconService = new TrayIconService(
                FocusInputBox,
                ToggleCardsVisibility,
                ToggleShowCompleted,
                ToggleLaunchAtStartup,
                ExitApplication);

            _trayIconService.UpdateCardsVisible(_settingsService.Settings.CardsVisible);
            _trayIconService.UpdateShowCompleted(_settingsService.Settings.ShowCompleted);
            _trayIconService.UpdateLaunchAtStartup(_autostartService.IsEnabled());

            _settingsService.SettingsChanged += OnSettingsChanged;

            if (_settingsService.Settings.CardsVisible)
            {
                _cardHostWindow.ShowCardSurface();
            }
            else
            {
                _cardHostWindow.HideCardSurface();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (!_isExiting)
            {
                _isExiting = true;
            }

            if (_trayIconService != null)
            {
                _trayIconService.Dispose();
            }

            if (_globalHotkeyService != null)
            {
                _globalHotkeyService.Dispose();
            }

            if (_singleInstanceService != null)
            {
                _singleInstanceService.Dispose();
            }

            base.OnExit(e);
        }

        private void OnHotkeyPressed(object sender, EventArgs e)
        {
            FocusInputBox();
        }

        private void OnCommandReceived(object sender, string command)
        {
            if (string.Equals(command, SingleInstanceService.ShowInputCommand, StringComparison.OrdinalIgnoreCase))
            {
                Dispatcher.BeginInvoke(new Action(FocusInputBox));
            }
        }

        private void FocusInputBox()
        {
            if (_settingsService != null && !_settingsService.Settings.CardsVisible)
            {
                _settingsService.UpdateCardsVisible(true);
            }

            _cardHostWindow.ShowCardSurface();
            _cardHostWindow.FocusInputBox();
        }

        private void ToggleCardsVisibility()
        {
            bool nextState = !_settingsService.Settings.CardsVisible;
            _settingsService.UpdateCardsVisible(nextState);

            if (nextState)
            {
                _cardHostWindow.ShowCardSurface();
            }
            else
            {
                _cardHostWindow.HideCardSurface();
            }
        }

        private void ToggleShowCompleted()
        {
            _settingsService.UpdateShowCompleted(!_settingsService.Settings.ShowCompleted);
        }

        private void ToggleLaunchAtStartup()
        {
            bool enable = !_autostartService.IsEnabled();
            _autostartService.SetEnabled(enable);
            _trayIconService.UpdateLaunchAtStartup(enable);
        }

        private void OnSettingsChanged(object sender, EventArgs e)
        {
            if (_trayIconService == null)
            {
                return;
            }

            _trayIconService.UpdateCardsVisible(_settingsService.Settings.CardsVisible);
            _trayIconService.UpdateShowCompleted(_settingsService.Settings.ShowCompleted);
        }

        private void ExitApplication()
        {
            _isExiting = true;

            if (_cardHostWindow != null)
            {
                _cardHostWindow.ForceClose();
            }

            Shutdown();
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(
                "应用发生未处理异常，程序将继续运行。\n\n" + e.Exception.Message,
                "MiniTodo",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            e.Handled = true;
        }
    }
}

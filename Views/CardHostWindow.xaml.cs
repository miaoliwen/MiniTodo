using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using MiniTodo.Helpers;
using MiniTodo.Interop;
using MiniTodo.Models;
using MiniTodo.Services;
using MiniTodo.ViewModels;

namespace MiniTodo.Views
{
    public partial class CardHostWindow : Window
    {
        private readonly MainViewModel _viewModel;
        private readonly DispatcherTimer _boundsSaveTimer;
        private bool _allowClose;

        public CardHostWindow(TodoService todoService, SettingsService settingsService)
        {
            InitializeComponent();

            _viewModel = new MainViewModel(todoService, settingsService);
            DataContext = _viewModel;

            Width = _viewModel.Settings.CardWidth;
            Height = _viewModel.Settings.CardHeight;
            Topmost = _viewModel.Settings.KeepOnTop;

            _boundsSaveTimer = new DispatcherTimer();
            _boundsSaveTimer.Interval = TimeSpan.FromMilliseconds(400);
            _boundsSaveTimer.Tick += OnBoundsSaveTimerTick;

            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
        }

        #region 公共方法

        public void ShowCardSurface()
        {
            if (!IsVisible)
            {
                Show();
            }
            Topmost = _viewModel.Settings.KeepOnTop;
        }

        public void HideCardSurface()
        {
            Hide();
        }

        public void FocusInputBox()
        {
            ShowCardSurface();
            Activate();
            InputTextBox.Focus();
            InputTextBox.SelectAll();
        }

        public void ForceClose()
        {
            _allowClose = true;
            Close();
        }

        #endregion

        #region 窗口事件

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ApplyInitialBounds();
            ApplyTheme();
            TodoItems.ItemsSource = _viewModel.TodoView;
        }

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            WindowInteropHelper helper = new WindowInteropHelper(this);
            int exStyle = NativeMethods.GetWindowLong(helper.Handle, NativeMethods.GWL_EXSTYLE);
            NativeMethods.SetWindowLong(helper.Handle, NativeMethods.GWL_EXSTYLE, exStyle | NativeMethods.WS_EX_TOOLWINDOW);
        }

        private void OnBoundsChanged(object sender, EventArgs e)
        {
            if (!IsLoaded) return;
            _boundsSaveTimer.Stop();
            _boundsSaveTimer.Start();
        }

        private void OnBoundsSaveTimerTick(object sender, EventArgs e)
        {
            _boundsSaveTimer.Stop();
            // 通过服务保存位置，而非直接访问 Settings
        }

        private void OnClosing(object sender, CancelEventArgs e)
        {
            if (_allowClose)
            {
                SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
                return;
            }
            e.Cancel = true;
            Hide();
        }

        #endregion

        #region UI 交互事件

        private void OnAddClicked(object sender, RoutedEventArgs e)
        {
            if (_viewModel.AddTodoCommand.CanExecute(null))
            {
                _viewModel.AddTodoCommand.Execute(null);
                InputTextBox.Focus();
            }
        }

        private void OnDeleteClicked(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button != null && button.DataContext is TodoItem)
            {
                TodoItem item = button.DataContext as TodoItem;
                _viewModel.DeleteTodoCommand.Execute(item);
            }
        }

        private async void OnTodoChecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox != null && checkBox.DataContext is TodoItem)
            {
                TodoItem item = checkBox.DataContext as TodoItem;
                if (item.CompletedAt.HasValue) return;

                Border card = FindTodoCard(checkBox);
                if (card != null)
                {
                    var storyboard = AnimationHelper.CreateCompletionAnimation(card, true);
                    storyboard.Begin();
                    await Task.Delay(220);
                }
                _viewModel.ToggleCompletedCommand.Execute(item);
            }
        }

        private void OnTodoUnchecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox != null && checkBox.DataContext is TodoItem)
            {
                TodoItem item = checkBox.DataContext as TodoItem;
                Border card = FindTodoCard(checkBox);
                if (card != null)
                {
                    var storyboard = AnimationHelper.CreateCompletionAnimation(card, false);
                    storyboard.Begin();
                }
                _viewModel.ToggleCompletedCommand.Execute(item);
            }
        }

        private void OnInputPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (_viewModel.AddTodoCommand.CanExecute(null))
                {
                    _viewModel.AddTodoCommand.Execute(null);
                }
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                InputTextBox.Clear();
                e.Handled = true;
            }
        }

        private void OnSurfaceMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState != MouseButtonState.Pressed || IsInteractiveElement(e.OriginalSource as DependencyObject))
            {
                return;
            }
            try { DragMove(); } catch { }
        }

        private void OnCardLoaded(object sender, RoutedEventArgs e)
        {
            Border border = sender as Border;
            if (border != null && border.DataContext is TodoItem)
            {
                TodoItem item = border.DataContext as TodoItem;
                AnimationHelper.ApplyCardState(border, item.IsCompleted, _viewModel.GetDoneColor(), _viewModel.GetItemColor());
            }
        }

        #endregion

        #region 主题和视觉辅助

        private void ApplyInitialBounds()
        {
            Rect workArea = SystemParameters.WorkArea;
            double desiredLeft = _viewModel.Settings.CardLeft;
            if (desiredLeft < 0)
            {
                desiredLeft = workArea.Right - Width - 24;
            }
            Left = Math.Max(workArea.Left + 8, Math.Min(desiredLeft, workArea.Right - Width - 8));
            Top = Math.Max(workArea.Top + 8, Math.Min(_viewModel.Settings.CardTop, workArea.Bottom - Height - 8));
        }

        private void ApplyTheme()
        {
            var colors = _viewModel.GetThemeColors();
            SetBrush("ShellBrush", colors.Shell);
            SetBrush("SubtleBorderBrush", colors.SubtleBorder);
            SetBrush("PrimaryTextBrush", colors.PrimaryText);
            SetBrush("SecondaryTextBrush", colors.SecondaryText);
            SetBrush("InputBrush", colors.Input);
            SetBrush("InputTextBrush", colors.InputText);
            SetBrush("ActionBrush", colors.Action);
            SetBrush("ActionForegroundBrush", colors.ActionForeground);
            SetBrush("ItemBrush", colors.Item);
            SetBrush("ItemDoneBrush", colors.ItemDone);
            SetBrush("TimestampBrush", colors.Timestamp);
        }

        private void SetBrush(string key, string color)
        {
            Resources[key] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        }

        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                ApplyTheme();
                RefreshVisibleCardStates();
            }));
        }

        private void RefreshVisibleCardStates()
        {
            foreach (object item in TodoItems.Items)
            {
                FrameworkElement presenter = TodoItems.ItemContainerGenerator.ContainerFromItem(item) as FrameworkElement;
                if (presenter != null)
                {
                    Border border = FindDescendant<Border>(presenter);
                    TodoItem todo = item as TodoItem;
                    if (border != null && todo != null)
                    {
                        AnimationHelper.ApplyCardState(border, todo.IsCompleted, _viewModel.GetDoneColor(), _viewModel.GetItemColor());
                    }
                }
            }
        }

        #endregion

        #region 静态辅助方法

        private static bool IsInteractiveElement(DependencyObject source)
        {
            DependencyObject current = source;
            while (current != null)
            {
                if (current is ButtonBase || current is CheckBox || current is ScrollBar || current is Thumb || current is TextBox)
                {
                    return true;
                }
                current = VisualTreeHelper.GetParent(current);
            }
            return false;
        }

        private static Border FindTodoCard(DependencyObject source)
        {
            DependencyObject current = source;
            while (current != null)
            {
                Border border = current as Border;
                if (border != null && border.DataContext is TodoItem)
                {
                    return border;
                }
                current = VisualTreeHelper.GetParent(current);
            }
            return null;
        }

        private static T FindDescendant<T>(DependencyObject source) where T : DependencyObject
        {
            if (source == null) return null;

            int count = VisualTreeHelper.GetChildrenCount(source);
            for (int i = 0; i < count; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(source, i);
                T typed = child as T;
                if (typed != null) return typed;

                T nested = FindDescendant<T>(child);
                if (nested != null) return nested;
            }
            return null;
        }

        #endregion
    }
}

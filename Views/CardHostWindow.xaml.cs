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
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Microsoft.Win32;
using MiniTodo.Interop;
using MiniTodo.Models;
using MiniTodo.Services;

namespace MiniTodo.Views
{
    public partial class CardHostWindow : Window
    {
        private readonly TodoService _todoService;
        private readonly SettingsService _settingsService;
        private readonly DispatcherTimer _boundsSaveTimer;
        private ICollectionView _todoView;
        private bool _allowClose;

        public CardHostWindow(TodoService todoService, SettingsService settingsService)
        {
            _todoService = todoService;
            _settingsService = settingsService;

            InitializeComponent();

            Width = _settingsService.Settings.CardWidth;
            Height = _settingsService.Settings.CardHeight;
            Topmost = _settingsService.Settings.KeepOnTop;

            _boundsSaveTimer = new DispatcherTimer();
            _boundsSaveTimer.Interval = TimeSpan.FromMilliseconds(400);
            _boundsSaveTimer.Tick += OnBoundsSaveTimerTick;

            _todoService.TodosChanged += OnTodosChanged;
            _settingsService.SettingsChanged += OnSettingsChanged;
            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
        }

        public void ShowCardSurface()
        {
            if (!IsVisible)
            {
                Show();
            }

            Topmost = _settingsService.Settings.KeepOnTop;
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

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            ApplyInitialBounds();
            ApplyTheme();

            _todoView = CollectionViewSource.GetDefaultView(_todoService.Items);
            _todoView.Filter = FilterTodo;
            TodoItems.ItemsSource = _todoView;
            RefreshView();
        }

        private void OnSourceInitialized(object sender, EventArgs e)
        {
            WindowInteropHelper helper = new WindowInteropHelper(this);
            int exStyle = NativeMethods.GetWindowLong(helper.Handle, NativeMethods.GWL_EXSTYLE);
            NativeMethods.SetWindowLong(helper.Handle, NativeMethods.GWL_EXSTYLE, exStyle | NativeMethods.WS_EX_TOOLWINDOW);
        }

        private bool FilterTodo(object item)
        {
            TodoItem todo = item as TodoItem;
            if (todo == null)
            {
                return false;
            }

            return _settingsService.Settings.ShowCompleted || !todo.IsCompleted;
        }

        private void RefreshView()
        {
            if (_todoView != null)
            {
                _todoView.Refresh();
                EmptyState.Visibility = _todoView.IsEmpty ? Visibility.Visible : Visibility.Collapsed;
                Dispatcher.BeginInvoke(new Action(RefreshVisibleCardStates), DispatcherPriority.Loaded);
            }
        }

        private void OnTodosChanged(object sender, EventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(RefreshView));
        }

        private void OnSettingsChanged(object sender, EventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                Topmost = _settingsService.Settings.KeepOnTop;
                RefreshView();
            }));
        }

        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(delegate
            {
                ApplyTheme();
                RefreshVisibleCardStates();
            }));
        }

        private void OnAddClicked(object sender, RoutedEventArgs e)
        {
            AddFromInput();
        }

        private void OnDeleteClicked(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            if (button == null)
            {
                return;
            }

            TodoItem item = button.DataContext as TodoItem;
            _todoService.Delete(item);
        }

        private void OnCardLoaded(object sender, RoutedEventArgs e)
        {
            Border border = sender as Border;
            if (border == null)
            {
                return;
            }

            TodoItem item = border.DataContext as TodoItem;
            if (item == null)
            {
                return;
            }

            EnsureMutableTransforms(border);
            ApplyCardState(border, item.IsCompleted);
        }

        private async void OnTodoChecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox == null)
            {
                return;
            }

            TodoItem item = checkBox.DataContext as TodoItem;
            if (item == null || item.CompletedAt.HasValue)
            {
                return;
            }

            AnimateCompletion(checkBox, true);
            await Task.Delay(220);
            _todoService.SetCompleted(item, true);
        }

        private void OnTodoUnchecked(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            if (checkBox == null)
            {
                return;
            }

            TodoItem item = checkBox.DataContext as TodoItem;
            if (item == null)
            {
                return;
            }

            AnimateCompletion(checkBox, false);
            _todoService.SetCompleted(item, false);
        }

        private void OnInputPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddFromInput();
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

            try
            {
                DragMove();
            }
            catch
            {
            }
        }

        private void ApplyInitialBounds()
        {
            Rect workArea = SystemParameters.WorkArea;
            double desiredLeft = _settingsService.Settings.CardLeft;
            if (desiredLeft < 0)
            {
                desiredLeft = workArea.Right - Width - 24;
            }

            Left = Math.Max(workArea.Left + 8, Math.Min(desiredLeft, workArea.Right - Width - 8));
            Top = Math.Max(workArea.Top + 8, Math.Min(_settingsService.Settings.CardTop, workArea.Bottom - Height - 8));
        }

        private void OnBoundsChanged(object sender, EventArgs e)
        {
            if (!IsLoaded)
            {
                return;
            }

            _boundsSaveTimer.Stop();
            _boundsSaveTimer.Start();
        }

        private void OnBoundsSaveTimerTick(object sender, EventArgs e)
        {
            _boundsSaveTimer.Stop();
            _settingsService.UpdateCardBounds(Left, Top, Width, Height);
        }

        private void OnClosing(object sender, CancelEventArgs e)
        {
            if (_allowClose)
            {
                SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
                return;
            }

            e.Cancel = true;
            _settingsService.UpdateCardsVisible(false);
            Hide();
        }

        private void AddFromInput()
        {
            string text = InputTextBox.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                FocusInputBox();
                return;
            }

            _todoService.Add(text);
            InputTextBox.Clear();
            InputTextBox.Focus();
        }

        private void AnimateCompletion(CheckBox checkBox, bool completed)
        {
            Border card = FindTodoCard(checkBox);
            if (card == null)
            {
                return;
            }

            TransformGroup transforms = EnsureMutableTransforms(card);
            ScaleTransform scale = transforms.Children[0] as ScaleTransform;
            TranslateTransform translate = transforms.Children[1] as TranslateTransform;

            var storyboard = new Storyboard();
            storyboard.FillBehavior = FillBehavior.Stop;

            if (scale != null)
            {
                storyboard.Children.Add(CreateAnimation(scale, ScaleTransform.ScaleXProperty, completed ? 0.97 : 1.0));
                storyboard.Children.Add(CreateAnimation(scale, ScaleTransform.ScaleYProperty, completed ? 0.97 : 1.0));
            }

            if (translate != null)
            {
                storyboard.Children.Add(CreateAnimation(translate, TranslateTransform.XProperty, completed ? 8.0 : 0.0));
            }

            storyboard.Children.Add(CreateAnimation(card, OpacityProperty, completed ? 0.66 : 1.0));
            storyboard.Completed += delegate
            {
                ApplyCardState(card, completed);
            };
            storyboard.Begin();
        }

        private Timeline CreateAnimation(DependencyObject target, DependencyProperty property, double to)
        {
            var animation = new DoubleAnimation();
            animation.To = to;
            animation.Duration = TimeSpan.FromMilliseconds(220);
            animation.EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut };
            Storyboard.SetTarget(animation, target);
            Storyboard.SetTargetProperty(animation, new PropertyPath(property));
            return animation;
        }

        private void ApplyTheme()
        {
            bool dark = IsDarkModeEnabled();
            SetBrush("ShellBrush", dark ? "#F71F2937" : "#F7FFFFFF");
            SetBrush("SubtleBorderBrush", dark ? "#33FFFFFF" : "#18000000");
            SetBrush("PrimaryTextBrush", dark ? "#FFF9FAFB" : "#FF111827");
            SetBrush("SecondaryTextBrush", dark ? "#FFCBD5E1" : "#FF6B7280");
            SetBrush("InputBrush", dark ? "#FF334155" : "#FFF3F4F6");
            SetBrush("InputTextBrush", dark ? "#FFF8FAFC" : "#FF111827");
            SetBrush("ActionBrush", dark ? "#FF60A5FA" : "#FF111827");
            SetBrush("ActionForegroundBrush", dark ? "#FF0F172A" : "#FFFFFFFF");
            SetBrush("ItemBrush", GetItemColor());
            SetBrush("ItemDoneBrush", GetDoneColor());
            SetBrush("TimestampBrush", dark ? "#FF94A3B8" : "#FF94A3B8");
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
                        ApplyCardState(border, todo.IsCompleted);
                    }
                }
            }
        }

        private void ApplyCardState(Border card, bool completed)
        {
            TransformGroup transforms = EnsureMutableTransforms(card);
            ScaleTransform scale = transforms.Children[0] as ScaleTransform;
            TranslateTransform translate = transforms.Children[1] as TranslateTransform;

            card.Opacity = completed ? 0.66 : 1.0;
            card.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(completed ? GetDoneColor() : GetItemColor()));

            if (scale != null)
            {
                scale.ScaleX = completed ? 0.97 : 1.0;
                scale.ScaleY = completed ? 0.97 : 1.0;
            }

            if (translate != null)
            {
                translate.X = completed ? 8.0 : 0.0;
            }
        }

        private string GetItemColor()
        {
            return IsDarkModeEnabled() ? "#FF1E293B" : "#FFF8FAFC";
        }

        private string GetDoneColor()
        {
            return IsDarkModeEnabled() ? "#FF153524" : "#FFE8F5EE";
        }

        private void SetBrush(string key, string color)
        {
            Resources[key] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        }

        private static TransformGroup EnsureMutableTransforms(Border card)
        {
            TransformGroup group = card.RenderTransform as TransformGroup;
            bool invalid =
                group == null ||
                group.IsFrozen ||
                group.Children.Count < 2 ||
                !(group.Children[0] is ScaleTransform) ||
                !(group.Children[1] is TranslateTransform) ||
                group.Children[0].IsFrozen ||
                group.Children[1].IsFrozen;

            if (!invalid)
            {
                return group;
            }

            var newGroup = new TransformGroup();
            newGroup.Children.Add(new ScaleTransform(1.0, 1.0));
            newGroup.Children.Add(new TranslateTransform(0.0, 0.0));
            card.RenderTransform = newGroup;
            return newGroup;
        }

        private static bool IsDarkModeEnabled()
        {
            try
            {
                object value = Registry.GetValue(
                    @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                    "AppsUseLightTheme",
                    1);

                return Convert.ToInt32(value) == 0;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsInteractiveElement(DependencyObject source)
        {
            DependencyObject current = source;
            while (current != null)
            {
                if (current is ButtonBase ||
                    current is CheckBox ||
                    current is ScrollBar ||
                    current is Thumb ||
                    current is TextBox)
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
            if (source == null)
            {
                return null;
            }

            int count = VisualTreeHelper.GetChildrenCount(source);
            for (int i = 0; i < count; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(source, i);
                T typed = child as T;
                if (typed != null)
                {
                    return typed;
                }

                T nested = FindDescendant<T>(child);
                if (nested != null)
                {
                    return nested;
                }
            }

            return null;
        }
    }
}

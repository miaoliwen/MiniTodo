using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using MiniTodo.Helpers;
using MiniTodo.Infrastructure;
using MiniTodo.Models;
using MiniTodo.Services;

namespace MiniTodo.ViewModels
{
    /// <summary>
    /// 主窗口 ViewModel，管理待办事项的业务逻辑
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly TodoService _todoService;
        private readonly SettingsService _settingsService;
        private ICollectionView _todoView;
        private string _inputText;
        private bool _isEmpty;

        public MainViewModel(TodoService todoService, SettingsService settingsService)
        {
            _todoService = todoService;
            _settingsService = settingsService;

            // 初始化命令
            AddTodoCommand = new RelayCommand(AddTodo, CanAddTodo);
            DeleteTodoCommand = new RelayCommand<TodoItem>(DeleteTodo);
            ToggleCompletedCommand = new RelayCommand<TodoItem>(ToggleCompleted);

            // 初始化视图
            TodoView = CollectionViewSource.GetDefaultView(_todoService.Items);
            TodoView.Filter = FilterTodo;

            // 订阅事件
            _todoService.TodosChanged += OnTodosChanged;
            _settingsService.SettingsChanged += OnSettingsChanged;

            // 初始刷新
            RefreshView();
        }

        #region 属性

        public ICollectionView TodoView
        {
            get { return _todoView; }
            private set { SetProperty(ref _todoView, value); }
        }

        public string InputText
        {
            get { return _inputText; }
            set { SetProperty(ref _inputText, value); }
        }

        public bool IsEmpty
        {
            get { return _isEmpty; }
            private set { SetProperty(ref _isEmpty, value); }
        }

        public AppSettings Settings
        {
            get { return _settingsService.Settings; }
        }

        #endregion

        #region 命令

        public ICommand AddTodoCommand { get; private set; }
        public ICommand DeleteTodoCommand { get; private set; }
        public ICommand ToggleCompletedCommand { get; private set; }

        #endregion

        #region 公共方法

        /// <summary>
        /// 获取主题颜色
        /// </summary>
        public ThemeColors GetThemeColors()
        {
            return ThemeHelper.GetThemeColors();
        }

        /// <summary>
        /// 获取卡片颜色
        /// </summary>
        public string GetItemColor()
        {
            return ThemeHelper.IsDarkModeEnabled() ? "#FF1E293B" : "#FFF8FAFC";
        }

        /// <summary>
        /// 获取完成卡片颜色
        /// </summary>
        public string GetDoneColor()
        {
            return ThemeHelper.IsDarkModeEnabled() ? "#FF153524" : "#FFE8F5EE";
        }

        #endregion

        #region 私有方法

        private void AddTodo()
        {
            if (string.IsNullOrWhiteSpace(InputText))
            {
                return;
            }

            _todoService.Add(InputText);
            InputText = string.Empty;
        }

        private bool CanAddTodo()
        {
            return !string.IsNullOrWhiteSpace(InputText);
        }

        private void DeleteTodo(TodoItem item)
        {
            if (item != null)
            {
                _todoService.Delete(item);
            }
        }

        private void ToggleCompleted(TodoItem item)
        {
            if (item != null)
            {
                _todoService.SetCompleted(item, !item.IsCompleted);
            }
        }

        private bool FilterTodo(object item)
        {
            TodoItem todo = item as TodoItem;
            if (todo != null)
            {
                return _settingsService.Settings.ShowCompleted || !todo.IsCompleted;
            }
            return false;
        }

        private void RefreshView()
        {
            if (TodoView != null)
            {
                TodoView.Refresh();
                IsEmpty = TodoView.IsEmpty;
            }
            else
            {
                IsEmpty = true;
            }
        }

        private void OnTodosChanged(object sender, EventArgs e)
        {
            RefreshView();
        }

        private void OnSettingsChanged(object sender, EventArgs e)
        {
            RefreshView();
            OnPropertyChanged("Settings");
        }

        #endregion
    }
}

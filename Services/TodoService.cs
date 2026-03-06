using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using MiniTodo.Models;

namespace MiniTodo.Services
{
    public class TodoService
    {
        private readonly JsonFileStore _store;

        public TodoService()
        {
            _store = new JsonFileStore();
            Items = new ObservableCollection<TodoItem>(LoadItems());
        }

        public ObservableCollection<TodoItem> Items { get; private set; }

        public event EventHandler TodosChanged;

        public void Add(string text)
        {
            string normalized = (text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(normalized))
            {
                return;
            }

            int nextOrder = Items.Count == 0 ? 1 : Items.Max(item => item.Order) + 1;
            var todo = new TodoItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Text = normalized,
                IsCompleted = false,
                CreatedAt = DateTime.Now,
                CompletedAt = null,
                Order = nextOrder
            };

            Items.Add(todo);
            Save();
        }

        public void Delete(TodoItem item)
        {
            if (item == null)
            {
                return;
            }

            if (Items.Remove(item))
            {
                Save();
            }
        }

        public void SetCompleted(TodoItem item, bool isCompleted)
        {
            if (item == null)
            {
                return;
            }

            item.IsCompleted = isCompleted;
            item.CompletedAt = isCompleted ? DateTime.Now : (DateTime?)null;
            Save();
        }

        private List<TodoItem> LoadItems()
        {
            return _store.LoadTodos()
                .OrderBy(item => item.IsCompleted)
                .ThenBy(item => item.Order)
                .ThenBy(item => item.CreatedAt)
                .ToList();
        }

        private void Save()
        {
            foreach (TodoItem item in Items.Where(item => !item.IsCompleted).OrderBy(item => item.Order).ToList())
            {
                item.Order = Items.Where(todo => !todo.IsCompleted).OrderBy(todo => todo.Order).ToList().IndexOf(item) + 1;
            }

            _store.SaveTodos(Items);
            OnTodosChanged();
        }

        private void OnTodosChanged()
        {
            var handler = TodosChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}

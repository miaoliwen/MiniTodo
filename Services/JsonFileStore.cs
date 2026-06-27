using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using MiniTodo.Models;

namespace MiniTodo.Services
{
    public class JsonFileStore
    {
        private readonly string _basePath;
        private readonly string _todosPath;
        private readonly string _settingsPath;

        public JsonFileStore()
        {
            _basePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MiniTodo");
            _todosPath = Path.Combine(_basePath, "todos.json");
            _settingsPath = Path.Combine(_basePath, "settings.json");
            Directory.CreateDirectory(_basePath);
        }

        public List<TodoItem> LoadTodos()
        {
            return Load(_todosPath, new List<TodoItem>());
        }

        public void SaveTodos(IEnumerable<TodoItem> todos)
        {
            Save(_todosPath, new List<TodoItem>(todos));
        }

        public AppSettings LoadSettings()
        {
            return Load(_settingsPath, new AppSettings());
        }

        public void SaveSettings(AppSettings settings)
        {
            Save(_settingsPath, settings);
        }

        private T Load<T>(string path, T fallback)
        {
            if (!File.Exists(path))
            {
                return fallback;
            }

            try
            {
                using (FileStream stream = File.OpenRead(path))
                {
                    var serializer = new DataContractJsonSerializer(typeof(T));
                    return (T)serializer.ReadObject(stream);
                }
            }
            catch
            {
                return fallback;
            }
        }

        private void Save<T>(string path, T value)
        {
            string tempPath = path + ".tmp";

            using (MemoryStream memoryStream = new MemoryStream())
            {
                var serializer = new DataContractJsonSerializer(typeof(T));
                serializer.WriteObject(memoryStream, value);
                string json = Encoding.UTF8.GetString(memoryStream.ToArray());
                File.WriteAllText(tempPath, json, Encoding.UTF8);
            }

            if (File.Exists(path))
            {
                File.Delete(path);
            }

            File.Move(tempPath, path);
        }
    }
}

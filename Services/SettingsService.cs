using System;
using MiniTodo.Models;

namespace MiniTodo.Services
{
    public class SettingsService
    {
        private readonly JsonFileStore _store;

        public SettingsService()
        {
            _store = new JsonFileStore();
            Settings = _store.LoadSettings();
        }

        public AppSettings Settings { get; private set; }

        public event EventHandler SettingsChanged;

        public void UpdateCardsVisible(bool visible)
        {
            if (Settings.CardsVisible == visible)
            {
                return;
            }

            Settings.CardsVisible = visible;
            Save();
        }

        public void UpdateShowCompleted(bool showCompleted)
        {
            if (Settings.ShowCompleted == showCompleted)
            {
                return;
            }

            Settings.ShowCompleted = showCompleted;
            Save();
        }

        public void UpdateCardBounds(double left, double top, double width, double height)
        {
            Settings.CardLeft = left;
            Settings.CardTop = top;
            Settings.CardWidth = width;
            Settings.CardHeight = height;
            Save();
        }

        public void Save()
        {
            _store.SaveSettings(Settings);
            OnSettingsChanged();
        }

        private void OnSettingsChanged()
        {
            var handler = SettingsChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}

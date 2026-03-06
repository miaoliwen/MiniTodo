using System;
using System.Windows.Interop;
using MiniTodo.Interop;

namespace MiniTodo.Services
{
    public class GlobalHotkeyService : IDisposable
    {
        private const int HotkeyId = 1001;
        private HwndSource _source;
        private bool _registered;

        public event EventHandler HotkeyPressed;

        public void Initialize()
        {
            if (_source != null)
            {
                return;
            }

            var parameters = new HwndSourceParameters("MiniTodoHotkeyWindow");
            parameters.Width = 0;
            parameters.Height = 0;
            parameters.ParentWindow = new IntPtr(-3);
            parameters.WindowStyle = 0;

            _source = new HwndSource(parameters);
            _source.AddHook(WndProc);
            _registered = NativeMethods.RegisterHotKey(
                _source.Handle,
                HotkeyId,
                (uint)(NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT),
                (uint)System.Windows.Forms.Keys.T);
        }

        public void Dispose()
        {
            if (_source != null)
            {
                if (_registered)
                {
                    NativeMethods.UnregisterHotKey(_source.Handle, HotkeyId);
                }

                _source.RemoveHook(WndProc);
                _source.Dispose();
                _source = null;
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == NativeMethods.WM_HOTKEY && wParam.ToInt32() == HotkeyId)
            {
                var handler = HotkeyPressed;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }

                handled = true;
            }

            return IntPtr.Zero;
        }
    }
}

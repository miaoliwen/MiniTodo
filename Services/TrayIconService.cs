using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace MiniTodo.Services
{
    public class TrayIconService : IDisposable
    {
        private readonly NotifyIcon _notifyIcon;
        private readonly ToolStripMenuItem _toggleCardsItem;
        private readonly ToolStripMenuItem _showCompletedItem;
        private readonly ToolStripMenuItem _launchAtStartupItem;

        public TrayIconService(
            Action showQuickAdd,
            Action toggleCards,
            Action toggleShowCompleted,
            Action toggleLaunchAtStartup,
            Action exitApplication)
        {
            _toggleCardsItem = new ToolStripMenuItem("隐藏卡片", null, delegate { toggleCards(); });
            _showCompletedItem = new ToolStripMenuItem("显示已完成", null, delegate { toggleShowCompleted(); });
            _launchAtStartupItem = new ToolStripMenuItem("开机启动", null, delegate { toggleLaunchAtStartup(); });

            var menu = new ContextMenuStrip();
            menu.Items.Add(new ToolStripMenuItem("新建待办", null, delegate { showQuickAdd(); }));
            menu.Items.Add(_toggleCardsItem);
            menu.Items.Add(_showCompletedItem);
            menu.Items.Add(_launchAtStartupItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("退出", null, delegate { exitApplication(); }));

            _notifyIcon = new NotifyIcon();
            _notifyIcon.Icon = LoadTrayIcon();
            _notifyIcon.Text = "MiniTodo - 双击快速记录";
            _notifyIcon.ContextMenuStrip = menu;
            _notifyIcon.Visible = true;
            _notifyIcon.BalloonTipTitle = "MiniTodo";
            _notifyIcon.BalloonTipText = "已驻留到系统托盘，双击可快速写待办。";
            _notifyIcon.ShowBalloonTip(2500);
            _notifyIcon.DoubleClick += delegate { showQuickAdd(); };
        }

        public void UpdateCardsVisible(bool visible)
        {
            _toggleCardsItem.Text = visible ? "隐藏卡片" : "显示卡片";
        }

        public void UpdateShowCompleted(bool showCompleted)
        {
            _showCompletedItem.Checked = showCompleted;
        }

        public void UpdateLaunchAtStartup(bool enabled)
        {
            _launchAtStartupItem.Checked = enabled;
        }

        public void Dispose()
        {
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
            }
        }

        private static Icon LoadTrayIcon()
        {
            try
            {
                string exePath = Process.GetCurrentProcess().MainModule.FileName;
                Icon icon = Icon.ExtractAssociatedIcon(exePath);
                if (icon != null)
                {
                    return icon;
                }
            }
            catch
            {
            }

            return SystemIcons.Information;
        }
    }
}

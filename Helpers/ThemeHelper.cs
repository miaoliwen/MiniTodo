using System;
using System.Windows.Media;
using Microsoft.Win32;

namespace MiniTodo.Helpers
{
    /// <summary>
    /// 主题辅助类，处理暗色/亮色主题相关逻辑
    /// </summary>
    public static class ThemeHelper
    {
        /// <summary>
        /// 检测系统是否启用暗色模式
        /// </summary>
        public static bool IsDarkModeEnabled()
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

        /// <summary>
        /// 获取主题颜色配置
        /// </summary>
        public static ThemeColors GetThemeColors()
        {
            bool dark = IsDarkModeEnabled();
            return new ThemeColors
            {
                Shell = dark ? "#F71F2937" : "#F7FFFFFF",
                SubtleBorder = dark ? "#33FFFFFF" : "#18000000",
                PrimaryText = dark ? "#FFF9FAFB" : "#FF111827",
                SecondaryText = dark ? "#FFCBD5E1" : "#FF6B7280",
                Input = dark ? "#FF334155" : "#FFF3F4F6",
                InputText = dark ? "#FFF8FAFC" : "#FF111827",
                Action = dark ? "#FF60A5FA" : "#FF111827",
                ActionForeground = dark ? "#FF0F172A" : "#FFFFFFFF",
                Item = dark ? "#FF1E293B" : "#FFF8FAFC",
                ItemDone = dark ? "#FF153524" : "#FFE8F5EE",
                Timestamp = "#FF94A3B8"
            };
        }
    }

    /// <summary>
    /// 主题颜色配置
    /// </summary>
    public class ThemeColors
    {
        public string Shell { get; set; }
        public string SubtleBorder { get; set; }
        public string PrimaryText { get; set; }
        public string SecondaryText { get; set; }
        public string Input { get; set; }
        public string InputText { get; set; }
        public string Action { get; set; }
        public string ActionForeground { get; set; }
        public string Item { get; set; }
        public string ItemDone { get; set; }
        public string Timestamp { get; set; }
    }
}

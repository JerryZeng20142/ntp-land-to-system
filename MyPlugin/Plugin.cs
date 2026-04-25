using ClassIsland.Core;
using ClassIsland.Core.Abstractions;
using ClassIsland.Core.Attributes;
using ClassIsland.Core.Controls;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Runtime.InteropServices;

namespace MyPlugin;

[PluginEntrance]
public class Plugin : PluginBase
{
    // 定义 SYSTEMTIME 结构体
    [StructLayout(LayoutKind.Sequential)]
    public struct SYSTEMTIME
    {
        public ushort wYear;
        public ushort wMonth;
        public ushort wDayOfWeek;
        public ushort wDay;
        public ushort wHour;
        public ushort wMinute;
        public ushort wSecond;
        public ushort wMilliseconds;
    }

    // 导入 Windows API 函数
    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool SetLocalTime(ref SYSTEMTIME time);

    [DllImport("kernel32.dll", SetLastError = true)]
    public static extern bool GetLocalTime(ref SYSTEMTIME time);

    public override void Initialize(HostBuilderContext context, IServiceCollection services)
    {
        AppBase.Current.AppStarted += async (_, _) => 
        {
            try
            {
                // 获取当前时间
                var currentTime = DateTime.Now;
                
                // 转换为 SYSTEMTIME 结构体
                SYSTEMTIME st = new SYSTEMTIME
                {
                    wYear = (ushort)currentTime.Year,
                    wMonth = (ushort)currentTime.Month,
                    wDay = (ushort)currentTime.Day,
                    wHour = (ushort)currentTime.Hour,
                    wMinute = (ushort)currentTime.Minute,
                    wSecond = (ushort)currentTime.Second,
                    wMilliseconds = (ushort)currentTime.Millisecond
                };

                // 设置系统时间
                bool result = SetLocalTime(ref st);

                if (result)
                {
                    await CommonTaskDialogs.ShowDialog("时间同步成功", $"系统时间已同步为: {currentTime.ToString()}");
                }
                else
                {
                    await CommonTaskDialogs.ShowDialog("时间同步失败", "无法设置系统时间，请确保以管理员权限运行 ClassIsland。");
                }
            }
            catch (Exception ex)
            {
                await CommonTaskDialogs.ShowDialog("错误", $"同步时间时发生错误: {ex.Message}");
            }
        };
    }
}
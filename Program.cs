using System;
using System.Windows.Forms;
using CL3_IF_DllSample.Models.Services;
using CL3_IF_DllSample.ViewModels;
using CL3_IF_DllSample.Views;

namespace CL3_IF_DllSample
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 依赖注入（简易版）
            var deviceService = new MockDeviceService(); // 替换为真实 DeviceService
            var storageService = new SqliteTimeSeriesStorageService();

            var mainVm = new MainViewModel(deviceService, storageService);
            var historyVm = new HistoryDataViewModel(storageService);

            var form = new MainForm(mainVm, historyVm);
            Application.Run(form);
        }
    }
}
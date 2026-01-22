using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using CL3_IF_DllSample.Models.Entities;
using CL3_IF_DllSample.Models.Services;

namespace CL3_IF_DllSample.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IDeviceService _deviceService;
        private readonly IDataStorageService _storageService;
        private readonly Timer _autoReadTimer;

        public ObservableCollection<string> LogMessages { get; } = new();
        public ObservableCollection<DeviceStatus> Devices { get; } = new();
        public int SelectedDeviceId { get; set; } = 0;

        public RelayCommand OpenCommand { get; }
        public RelayCommand CloseCommand { get; }
        public RelayCommand StartAutoReadCommand { get; }
        public RelayCommand StopAutoReadCommand { get; }

        private bool _isAutoReading = false;
        public bool IsAutoReading
        {
            get => _isAutoReading;
            set { _isAutoReading = value; OnPropertyChanged(); }
        }

        public MainViewModel(IDeviceService deviceService, IDataStorageService storageService)
        {
            _deviceService = deviceService;
            _storageService = storageService;

            for (int i = 0; i < 3; i++)
                Devices.Add(new DeviceStatus { Id = i });

            _deviceService.DeviceStatusChanged += (s, e) =>
            {
                Devices[e.DeviceId].IsConnected = e.IsConnected;
            };

            OpenCommand = new RelayCommand(OpenDevice);
            CloseCommand = new RelayCommand(CloseDevice);
            StartAutoReadCommand = new RelayCommand(StartAutoRead);
            StopAutoReadCommand = new RelayCommand(StopAutoRead);

            _autoReadTimer = new Timer(AutoReadCallback, null, Timeout.Infinite, 1); // 1ms 间隔
        }

        private async void OpenDevice()
        {
            var result = await _deviceService.OpenUsbCommunicationAsync(SelectedDeviceId, 1000);
            Log(result.Message);
        }

        private async void CloseDevice()
        {
            var result = await _deviceService.CloseCommunicationAsync(SelectedDeviceId);
            Log(result.Message);
        }

        private void StartAutoRead()
        {
            if (!_deviceService.IsConnected(SelectedDeviceId))
            {
                MessageBox.Show("请先连接设备！");
                return;
            }
            IsAutoReading = true;
            _autoReadTimer.Change(0, 1); // 立即启动，每1ms触发
        }

        private void StopAutoRead()
        {
            IsAutoReading = false;
            _autoReadTimer.Change(Timeout.Infinite, Timeout.Infinite);
        }

        private async void AutoReadCallback(object? state)
        {
            if (!IsAutoReading || !_deviceService.IsConnected(SelectedDeviceId)) return;

            var result = await _deviceService.GetMeasurementDataAsync(SelectedDeviceId);
            if (result.IsSuccess && result.Data != null)
            {
                await _storageService.SaveMeasurementDataAsync(result.Data);
                // 可选：Log($"写入: {result.Data.Value}");
            }
        }

        public void Log(string message)
        {
            var msg = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
            if (LogMessages.Count > 500) LogMessages.RemoveAt(0);
            LogMessages.Add(msg);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
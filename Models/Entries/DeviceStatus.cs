using System.ComponentModel;

namespace CL3_IF_DllSample.Models.Entities
{
    public class DeviceStatus : INotifyPropertyChanged
    {
        private bool _isConnected;
        public int Id { get; set; }
        public string DisplayName => $"设备 {Id}";

        public bool IsConnected
        {
            get => _isConnected;
            set
            {
                _isConnected = value;
                OnPropertyChanged(nameof(IsConnected));
                OnPropertyChanged(nameof(StatusText));
            }
        }

        public string StatusText => IsConnected ? "已连接" : "未连接";

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
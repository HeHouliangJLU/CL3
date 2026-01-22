using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using CL3_IF_DllSample.Models.Services;

namespace CL3_IF_DllSample.ViewModels
{
    public class HistoryDataViewModel : INotifyPropertyChanged
    {
        private readonly IDataStorageService _storage;
        public RelayCommand QueryCommand { get; }
        public RelayCommand ExportCommand { get; }

        public DateTime StartTime { get; set; } = DateTime.Now.AddMinutes(-1);
        public DateTime EndTime { get; set; } = DateTime.Now;
        public int SelectedDeviceId { get; set; } = 0;
        public StatisticsResult? Stats { get; private set; }

        public HistoryDataViewModel(IDataStorageService storage)
        {
            _storage = storage;
            QueryCommand = new RelayCommand(Query);
            ExportCommand = new RelayCommand(Export);
        }

        private async void Query()
        {
            try
            {
                var stats = await _storage.ComputeStatisticsAsync(StartTime, EndTime, SelectedDeviceId);
                Stats = stats;
                OnPropertyChanged(nameof(Stats));
                MessageBox.Show($"查询完成！共 {stats.Count} 条记录。");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"错误: {ex.Message}");
            }
        }

        private async void Export()
        {
            using var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"export_{DateTime.Now:yyyyMMdd_HHmmss}.csv" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                await _storage.ExportToCsvAsync(StartTime, EndTime, dlg.FileName, SelectedDeviceId);
                MessageBox.Show("导出成功！");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
// 在设计器中添加：
// - TabControl (tabControl1)
//   - TabPage: tabPageLive (实时)
//     - ListBox: listBoxLog
//     - Buttons: btnOpen, btnClose, btnStart, btnStop
//     - RadioButtons: rb0, rb1, rb2
//   - TabPage: tabPageHistory (历史)
//     - DateTimePickers: dtpStart, dtpEnd
//     - ComboBox: cmbDevice
//     - Buttons: btnQuery, btnExport
//     - Labels: lblCount, lblMin, lblMax, lblMean...

using System;
using System.Windows.Forms;
using CL3_IF_DllSample.ViewModels;

namespace CL3_IF_DllSample.Views
{
    public partial class MainForm : Form
    {
        private readonly MainViewModel _liveVm;
        private readonly HistoryDataViewModel _historyVm;

        public MainForm(MainViewModel liveVm, HistoryDataViewModel historyVm)
        {
            InitializeComponent();
            _liveVm = liveVm;
            _historyVm = historyVm;
            BindLiveTab();
            BindHistoryTab();
        }

        private void BindLiveTab()
        {
            listBoxLog.DataSource = _liveVm.LogMessages;
            rb0.CheckedChanged += (_, _) => { if (rb0.Checked) _liveVm.SelectedDeviceId = 0; };
            rb1.CheckedChanged += (_, _) => { if (rb1.Checked) _liveVm.SelectedDeviceId = 1; };
            rb2.CheckedChanged += (_, _) => { if (rb2.Checked) _liveVm.SelectedDeviceId = 2; };

            btnOpen.Click += (_, _) => _liveVm.OpenCommand.Execute(null);
            btnClose.Click += (_, _) => _liveVm.CloseCommand.Execute(null);
            btnStart.Click += (_, _) => _liveVm.StartAutoReadCommand.Execute(null);
            btnStop.Click += (_, _) => _liveVm.StopAutoReadCommand.Execute(null);
        }

        private void BindHistoryTab()
        {
            dtpStart.Value = _historyVm.StartTime;
            dtpEnd.Value = _historyVm.EndTime;
            cmbDevice.SelectedIndex = 0;

            dtpStart.ValueChanged += (_, _) => _historyVm.StartTime = dtpStart.Value;
            dtpEnd.ValueChanged += (_, _) => _historyVm.EndTime = dtpEnd.Value;
            cmbDevice.SelectedIndexChanged += (_, _) => _historyVm.SelectedDeviceId = cmbDevice.SelectedIndex;

            btnQuery.Click += (_, _) => _historyVm.QueryCommand.Execute(null);
            btnExport.Click += (_, _) => _historyVm.ExportCommand.Execute(null);

            // 绑定统计结果（简单方式：手动更新）
            _historyVm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(_historyVm.Stats) && _historyVm.Stats != null)
                {
                    lblCount.Text = _historyVm.Stats.Count.ToString();
                    lblMin.Text = _historyVm.Stats.Min.ToString("F3");
                    lblMax.Text = _historyVm.Stats.Max.ToString("F3");
                    lblMean.Text = _historyVm.Stats.Mean.ToString("F3");
                    lblStdDev.Text = _historyVm.Stats.StdDev.ToString("F3");
                }
            };
        }
    }
}
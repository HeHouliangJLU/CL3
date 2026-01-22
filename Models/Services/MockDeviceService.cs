using System;
using System.Threading.Tasks;
using CL3_IF_DllSample.Models.Entities;

namespace CL3_IF_DllSample.Models.Services
{
    public class MockDeviceService : IDeviceService
    {
        private readonly bool[] _connected = new bool[3];
        private readonly Random _random = new Random();
        public event EventHandler<DeviceStatusChangedEventArgs>? DeviceStatusChanged;

        public bool IsConnected(int deviceId) => deviceId >= 0 && deviceId < _connected.Length && _connected[deviceId];

        public Task<OperationResult> OpenUsbCommunicationAsync(int deviceId, uint timeout)
        {
            if (deviceId < 0 || deviceId >= _connected.Length)
                return Task.FromResult(OperationResult.Failure("无效设备ID"));

            _connected[deviceId] = true;
            DeviceStatusChanged?.Invoke(this, new(deviceId, true));
            return Task.FromResult(OperationResult.Success());
        }

        public Task<OperationResult> CloseCommunicationAsync(int deviceId)
        {
            if (deviceId < 0 || deviceId >= _connected.Length)
                return Task.FromResult(OperationResult.Failure("无效设备ID"));

            _connected[deviceId] = false;
            DeviceStatusChanged?.Invoke(this, new(deviceId, false));
            return Task.FromResult(OperationResult.Success());
        }

        public Task<OperationResult<MeasurementDataRecord>> GetMeasurementDataAsync(int deviceId)
        {
            if (!IsConnected(deviceId))
                return Task.FromResult(OperationResult<MeasurementDataRecord>.Failure("设备未连接"));

            var record = new MeasurementDataRecord
            {
                DeviceId = deviceId,
                TimestampTicks = DateTime.Now.Ticks,
                Value = 100.0 + _random.NextDouble() * 10 // 模拟 100～110 的测量值
            };
            return Task.FromResult(OperationResult<MeasurementDataRecord>.Success(record));
        }
    }
}
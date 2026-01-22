using System;
using System.Threading.Tasks;
using CL3_IF_DllSample.Models.Entities;

namespace CL3_IF_DllSample.Models.Services
{
    public interface IDeviceService
    {
        Task<OperationResult> OpenUsbCommunicationAsync(int deviceId, uint timeout);
        Task<OperationResult> CloseCommunicationAsync(int deviceId);
        Task<OperationResult<MeasurementDataRecord>> GetMeasurementDataAsync(int deviceId);
        event EventHandler<DeviceStatusChangedEventArgs> DeviceStatusChanged;
        bool IsConnected(int deviceId);
    }

    public class OperationResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public static OperationResult Success() => new() { IsSuccess = true };
        public static OperationResult Failure(string message) => new() { IsSuccess = false, Message = message };
    }

    public class OperationResult<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public static OperationResult<T> Success(T data) => new() { IsSuccess = true, Data = data };
        public static OperationResult<T> Failure(string message) => new() { IsSuccess = false, Message = message };
    }

    public class DeviceStatusChangedEventArgs : EventArgs
    {
        public int DeviceId { get; }
        public bool IsConnected { get; }
        public DeviceStatusChangedEventArgs(int deviceId, bool isConnected)
        {
            DeviceId = deviceId;
            IsConnected = isConnected;
        }
    }
}
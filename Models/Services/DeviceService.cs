using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CL3_IF_DllSample.Models.Entities;

namespace CL3_IF_DllSample.Models.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly bool[] _isConnected = new bool[NativeMethods.CL3IF_MAX_DEVICE_COUNT];
        public event EventHandler<DeviceStatusChangedEventArgs>? DeviceStatusChanged;

        // 这里需要一个线程安全的机制来处理异步操作，例如使用 SemaphoreSlim
        // 为简化，此处直接调用，实际项目中应确保线程安全
        public async Task<OperationResult> OpenUsbCommunicationAsync(int deviceId, uint timeout)
        {
            var result = await Task.Run(() =>
            {
                int rc = NativeMethods.CL3IF_OpenUsbCommunication(deviceId, timeout);
                return rc == NativeMethods.CL3IF_RC_OK ?
                    OperationResult.Success() :
                    OperationResult.Failure($"USB Open Error: {rc}", rc);
            });

            if (result.IsSuccess)
            {
                _isConnected[deviceId] = true;
                OnDeviceStatusChanged(deviceId, true);
            }
            return result;
        }

        public async Task<OperationResult> CloseCommunicationAsync(int deviceId)
        {
            var result = await Task.Run(() =>
            {
                int rc = NativeMethods.CL3IF_CloseCommunication(deviceId);
                return rc == NativeMethods.CL3IF_RC_OK ?
                    OperationResult.Success() :
                    OperationResult.Failure($"Close Error: {rc}", rc);
            });

            if (result.IsSuccess)
            {
                _isConnected[deviceId] = false;
                OnDeviceStatusChanged(deviceId, false);
            }
            return result;
        }

        // 示例：获取测量数据
        public async Task<OperationResult<CL3IF_MEASUREMENT_DATA[]>> GetMeasurementDataAsync(int deviceId, int outCount)
        {
            return await Task.Run(() =>
            {
                // 分配非托管内存
                int structSize = Marshal.SizeOf(typeof(CL3IF_ADD_INFO)) +
                                outCount * Marshal.SizeOf(typeof(CL3IF_OUTMEASUREMENT_DATA));
                IntPtr ptr = Marshal.AllocHGlobal(structSize);

                try
                {
                    int rc = NativeMethods.CL3IF_GetMeasurementData(deviceId, ptr);
                    if (rc != NativeMethods.CL3IF_RC_OK)
                    {
                        return OperationResult<CL3IF_MEASUREMENT_DATA[]>.Failure($"GetMeasurementData Error: {rc}", rc);
                    }

                    // 从非托管内存读取数据
                    var addInfo = Marshal.PtrToStructure<CL3IF_ADD_INFO>(ptr);
                    var outDataArray = new CL3IF_OUTMEASUREMENT_DATA[outCount];
                    IntPtr outDataPtr = IntPtr.Add(ptr, Marshal.SizeOf(typeof(CL3IF_ADD_INFO)));
                    for (int i = 0; i < outCount; i++)
                    {
                        outDataArray[i] = Marshal.PtrToStructure<CL3IF_OUTMEASUREMENT_DATA>(outDataPtr);
                        outDataPtr = IntPtr.Add(outDataPtr, Marshal.SizeOf(typeof(CL3IF_OUTMEASUREMENT_DATA)));
                    }

                    var measurementData = new CL3IF_MEASUREMENT_DATA { addInfo = addInfo, outMeasurementData = outDataArray };
                    return OperationResult<CL3IF_MEASUREMENT_DATA[]>.Success(new[] { measurementData });
                }
                finally
                {
                    Marshal.FreeHGlobal(ptr);
                }
            });
        }

        // ... 实现其他方法

        protected virtual void OnDeviceStatusChanged(int deviceId, bool isConnected)
        {
            DeviceStatusChanged?.Invoke(this, new DeviceStatusChangedEventArgs(deviceId, isConnected));
        }
    }
}
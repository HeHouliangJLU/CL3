using System;
using System.Threading.Tasks;
using CL3_IF_DllSample.Models.Entities;

namespace CL3_IF_DllSample.Models.Services
{
    // 预留的数据发送接口
    public interface IDataTransmissionService
    {
        // 发送单条数据
        Task SendSingleAsync(MeasurementDataRecord record);
        // 开始连续发送（可能需要一个 CancellationToken 来取消）
        Task StartContinuousSendingAsync(Func<MeasurementDataRecord> dataProvider, TimeSpan interval);
        // 停止连续发送
        void StopContinuousSending();
    }
}
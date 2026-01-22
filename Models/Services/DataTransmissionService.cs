using System;
using System.Threading;
using System.Threading.Tasks;

namespace CL3_IF_DllSample.Models.Services
{
    // 这里可以使用 TCP/UDP, Named Pipes, Memory Mapped Files, 或消息队列
    public class DataTransmissionService : IDataTransmissionService
    {
        private CancellationTokenSource? _cts;

        public async Task SendSingleAsync(MeasurementDataRecord record)
        {
            // TODO: 实际的单条数据发送逻辑
            await Task.Delay(1); // 模拟
        }

        public async Task StartContinuousSendingAsync(Func<MeasurementDataRecord> dataProvider, TimeSpan interval)
        {
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            while (!token.IsCancellationRequested)
            {
                try
                {
                    var data = dataProvider();
                    await SendSingleAsync(data);
                    await Task.Delay(interval, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    // 记录日志或处理异常
                    Console.WriteLine($"发送错误: {ex.Message}");
                    await Task.Delay(TimeSpan.FromSeconds(1), token); // 稍后重试
                }
            }
        }

        public void StopContinuousSending()
        {
            _cts?.Cancel();
        }
    }
}
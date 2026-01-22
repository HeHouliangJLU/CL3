using System;

namespace CL3_IF_DllSample.Models.Entities
{
    public class MeasurementDataRecord
    {
        public long Id { get; set; }
        public int DeviceId { get; set; }
        public long TimestampTicks { get; set; } // .NET Ticks (100ns 精度)
        public double Value { get; set; }

        // 方便 UI 显示
        public DateTime Timestamp => new DateTime(TimestampTicks);
    }
}
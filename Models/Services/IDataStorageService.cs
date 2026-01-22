using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CL3_IF_DllSample.Models.Entities;

namespace CL3_IF_DllSample.Models.Services
{
    public interface IDataStorageService
    {
        Task SaveMeasurementDataAsync(MeasurementDataRecord record);
        Task<List<MeasurementDataRecord>> QueryRangeAsync(DateTime start, DateTime end, int deviceId = -1);
        Task<StatisticsResult> ComputeStatisticsAsync(DateTime start, DateTime end, int deviceId = -1);
        Task ExportToCsvAsync(DateTime start, DateTime end, string filePath, int deviceId = -1);
    }

    public class StatisticsResult
    {
        public int Count { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public double Mean { get; set; }
        public double Variance { get; set; }
        public double StdDev { get; set; }
    }
}
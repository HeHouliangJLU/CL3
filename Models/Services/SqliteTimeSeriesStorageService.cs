using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CL3_IF_DllSample.Models.Entities;

namespace CL3_IF_DllSample.Models.Services
{
    public class SqliteTimeSeriesStorageService : IDataStorageService
    {
        private readonly string _baseDirectory;
        private readonly object _connectionLock = new object();

        public SqliteTimeSeriesStorageService()
        {
            _baseDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TimeSeriesData");
            Directory.CreateDirectory(_baseDirectory);
        }

        private string GetDbPath(DateTime date) =>
            Path.Combine(_baseDirectory, $"data_{date:yyyy_MM_dd}.db");

        private void EnsureTableAndIndex(SQLiteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS measurements (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    device_id INTEGER NOT NULL,
                    timestamp_ticks INTEGER NOT NULL,
                    value REAL NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_time ON measurements(timestamp_ticks);";
            cmd.ExecuteNonQuery();

            // 启用 WAL（每个连接都要设）
            using var pragma = conn.CreateCommand();
            pragma.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL; PRAGMA cache_size=10000;";
            pragma.ExecuteNonQuery();
        }

        public async Task SaveMeasurementDataAsync(MeasurementDataRecord record)
        {
            var dbPath = GetDbPath(record.Timestamp);
            await Task.Run(() =>
            {
                lock (_connectionLock)
                {
                    using var conn = new SQLiteConnection($"Data Source={dbPath};");
                    conn.Open();
                    EnsureTableAndIndex(conn);

                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = "INSERT INTO measurements (device_id, timestamp_ticks, value) VALUES ($device_id, $timestamp_ticks, $value)";
                    cmd.Parameters.AddWithValue("$device_id", record.DeviceId);
                    cmd.Parameters.AddWithValue("$timestamp_ticks", record.TimestampTicks);
                    cmd.Parameters.AddWithValue("$value", record.Value);
                    cmd.ExecuteNonQuery();
                }
            });
        }

        public async Task<List<MeasurementDataRecord>> QueryRangeAsync(DateTime start, DateTime end, int deviceId = -1)
        {
            var results = new List<MeasurementDataRecord>();
            var current = start.Date;

            while (current <= end.Date)
            {
                var dbPath = GetDbPath(current);
                if (File.Exists(dbPath))
                {
                    await Task.Run(() =>
                    {
                        using var conn = new SQLiteConnection($"Data Source={dbPath};");
                        conn.Open();
                        using var cmd = conn.CreateCommand();
                        cmd.CommandText = @"
                            SELECT device_id, timestamp_ticks, value 
                            FROM measurements 
                            WHERE timestamp_ticks BETWEEN $start AND $end";

                        if (deviceId >= 0)
                            cmd.CommandText += " AND device_id = $device_id";

                        cmd.Parameters.AddWithValue("$start", start.Ticks);
                        cmd.Parameters.AddWithValue("$end", end.Ticks);
                        if (deviceId >= 0)
                            cmd.Parameters.AddWithValue("$device_id", deviceId);

                        using var reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            results.Add(new MeasurementDataRecord
                            {
                                DeviceId = reader.GetInt32(0),
                                TimestampTicks = reader.GetInt64(1),
                                Value = reader.GetDouble(2)
                            });
                        }
                    });
                }
                current = current.AddDays(1);
            }

            results.Sort((a, b) => a.TimestampTicks.CompareTo(b.TimestampTicks));
            return results;
        }

        public async Task<StatisticsResult> ComputeStatisticsAsync(DateTime start, DateTime end, int deviceId = -1)
        {
            var data = await QueryRangeAsync(start, end, deviceId);
            if (data.Count == 0)
                return new StatisticsResult { Count = 0 };

            var values = data.Select(d => d.Value).ToArray();
            double sum = values.Sum();
            double mean = sum / values.Length;
            double variance = values.Select(v => Math.Pow(v - mean, 2)).Average();

            return new StatisticsResult
            {
                Count = values.Length,
                Min = values.Min(),
                Max = values.Max(),
                Mean = mean,
                Variance = variance,
                StdDev = Math.Sqrt(variance)
            };
        }

        public async Task ExportToCsvAsync(DateTime start, DateTime end, string filePath, int deviceId = -1)
        {
            var data = await QueryRangeAsync(start, end, deviceId);
            var lines = new List<string> { "Timestamp,DeviceId,Value" };
            lines.AddRange(data.Select(r => $"{r.Timestamp:yyyy-MM-dd HH:mm:ss.fff},{r.DeviceId},{r.Value}"));
            await File.WriteAllLinesAsync(filePath, lines);
        }
    }
}
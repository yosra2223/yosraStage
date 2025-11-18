using System.Text.Json;

namespace SmartMed.Application.AI.Services
{
    public interface ILatencyMonitorService
    {
        void Record(string model, long durationMs);
        long GetAverageLatency(string model);
        bool IsLatencyCritical(string model, long thresholdMs);
        string ExportLatencyJson(string model);
    }

    public class LatencyMonitorService : ILatencyMonitorService
    {
        private readonly Dictionary<string, List<(DateTime Timestamp, long Duration)>> _latencyMap = new();

        public void Record(string model, long durationMs)
        {
            if (!_latencyMap.ContainsKey(model))
                _latencyMap[model] = new();

            _latencyMap[model].Add((DateTime.UtcNow, durationMs));
        }

        public long GetAverageLatency(string model)
        {
            if (!_latencyMap.ContainsKey(model) || !_latencyMap[model].Any())
                return 0;

            return (long)_latencyMap[model].Average(x => x.Duration);
        }

        public bool IsLatencyCritical(string model, long thresholdMs)
        {
            var avg = GetAverageLatency(model);
            return avg > thresholdMs;
        }

        public string ExportLatencyJson(string model)
        {
            if (!_latencyMap.ContainsKey(model))
                return "{}";

            var export = new
            {
                Model = model,
                AverageMs = GetAverageLatency(model),
                Count = _latencyMap[model].Count,
                Last = _latencyMap[model].LastOrDefault()
            };

            return JsonSerializer.Serialize(export, new JsonSerializerOptions { WriteIndented = true });
        }
    }
}

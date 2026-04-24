using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rpm_Lab6
{
    public class MetricEvent
    {
        public string MetricName { get; }
        public double Value { get; }
        public double Threshold { get; }
        public DateTime Timestamp { get; }

        public MetricEvent(string metricName, double value, double threshold)
        {
            MetricName = metricName;
            Value = value;
            Threshold = threshold;
            Timestamp = DateTime.UtcNow;
        }
    }
}

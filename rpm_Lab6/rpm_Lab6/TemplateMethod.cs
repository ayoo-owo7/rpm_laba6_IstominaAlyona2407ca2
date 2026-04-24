using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static rpm_Lab6.Observer;
using static rpm_Lab6.Strategy;

namespace rpm_Lab6
{
    public class TemplateMethod
    {
        public abstract class NotificationChannel : INotificationObserver
        {
            private readonly IMessageFormatter _formatter;

            protected NotificationChannel(IMessageFormatter formatter)
            {
                _formatter = formatter;
            }
            public void Notify(MetricEvent @event)
            {
                string message = FormatMessage(@event);
                OpenChannel();
                Send(message);
                CloseChannel();
            }

            protected virtual string FormatMessage(MetricEvent @event) => _formatter.Format(@event);
            protected abstract void OpenChannel();
            protected abstract void Send(string message);
            protected abstract void CloseChannel();
        }

        public class ConsoleChannel : NotificationChannel
        {
            public ConsoleChannel(IMessageFormatter formatter) : base(formatter) { }

            protected override void OpenChannel() { }
            protected override void Send(string message) => Console.WriteLine(message);
            protected override void CloseChannel() { }
        }

        public class FileChannel : NotificationChannel
        {
            private readonly string _filePath;
            private StreamWriter? _writer;

            public FileChannel(IMessageFormatter formatter, string filePath) : base(formatter)
            {
                _filePath = filePath;
            }

            protected override void OpenChannel()
            {
                _writer = new StreamWriter(_filePath, append: true);
            }

            protected override void Send(string message)
            {
                _writer?.WriteLine(message);
                _writer?.Flush();
            }

            protected override void CloseChannel()
            {
                _writer?.Close();
                _writer?.Dispose();
            }
        }
        public class MonitoringSystem : MonitoringSubject
        {
            private readonly Dictionary<string, double> _thresholds = new();

            public void SetThreshold(string metric, double threshold) => _thresholds[metric] = threshold;

            public void SimulateMetricChange(string metricName, double currentValue)
            {
                Console.WriteLine($"\n Измерение метрики: {metricName} = {currentValue:F2}");

                if (_thresholds.TryGetValue(metricName, out double threshold) && currentValue > threshold)
                {
                    var @event = new MetricEvent(metricName, currentValue, threshold);
                    Console.WriteLine("Превышен порог! Отправка уведомлений...");
                    NotifyAll(@event);
                }
                else
                {
                    Console.WriteLine("В пределах нормы.");
                }
            }
        }
    }
}

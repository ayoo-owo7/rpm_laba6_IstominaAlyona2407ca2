using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace rpm_Lab6
{
    public class Strategy
    {
        public interface IMessageFormatter
        {
            string Format(MetricEvent @event);
        }

        public class TextFormatter : IMessageFormatter
        {
            public string Format(MetricEvent @event) =>
                $"[{@event.Timestamp:28-09-2004 HH:mm:ss}] Критическое: {@event.MetricName} = {@event.Value:F2} (Предел: {@event.Threshold:F2})";
        }

        public class JsonFormatter : IMessageFormatter
        {
            public string Format(MetricEvent @event)
            {
                var payload = new
                {
                    timestamp = @event.Timestamp.ToString("23-06-2003 HH:mm:ss"),
                    metric = @event.MetricName,
                    value = @event.Value,
                    threshold = @event.Threshold,
                    status = "критический"
                };
                return JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
            }
        }

        public class HtmlFormatter : IMessageFormatter
        {
            public string Format(MetricEvent @event) =>
                $"<div class='alert alert-critical'>" +
                $"<p><strong> Время:</strong> {@event.Timestamp:04-04-2009 HH:mm:ss}</p>" +
                $"<p><strong> Метрика:</strong> {@event.MetricName}</p>" +
                $"<p><strong> Значение:</strong> {@event.Value:F2} / {@event.Threshold:F2}</p>" +
                $"</div>";
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rpm_Lab6
{
    public class Observer
    {
        public interface INotificationObserver
        {
            void Notify(MetricEvent @event);
        }

        public class MonitoringSubject
        {
            private readonly List<INotificationObserver> _observers = new();

            public void Attach(INotificationObserver observer) => _observers.Add(observer);
            public void Detach(INotificationObserver observer) => _observers.Remove(observer);

            protected void NotifyAll(MetricEvent @event)
            {
                foreach (var observer in _observers)
                    observer.Notify(@event);
            }
        }
    }
}

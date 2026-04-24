using static rpm_Lab6.Strategy;
using static rpm_Lab6.TemplateMethod;

class Program
{
    static void Main()
    {
        var system = new MonitoringSystem();

        system.SetThreshold("CPU_Load", 85.0);
        system.SetThreshold("Memory_Usage", 90.0);
        system.SetThreshold("Network_Activity", 75.0);

        var consoleText = new ConsoleChannel(new TextFormatter());
        var consoleJson = new ConsoleChannel(new JsonFormatter());
        var fileHtml = new FileChannel(new HtmlFormatter(), "alerts_log.html");

        system.Attach(consoleText);
        system.Attach(consoleJson);
        system.Attach(fileHtml);

        system.SimulateMetricChange("CPU_Load", 72.5);   
        system.SimulateMetricChange("Memory_Usage", 94.3);
        system.SimulateMetricChange("Network_Activity", 88.1); 
        system.SimulateMetricChange("CPU_Load", 91.0);

        system.Detach(consoleJson);
        Console.WriteLine("\n Отписан консольный JSON-канал.");
        system.SimulateMetricChange("CPU_Load", 95.5);

        Console.WriteLine("\n Проверьте файл alerts_log.html для просмотра HTML-отчетов.");
    }
}

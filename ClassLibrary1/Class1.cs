using System;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClassLibrary1
{
    public class Class1 : IDisposable
    {
        public Class1()
        {
            var builder = Host.CreateDefaultBuilder();

            var host = builder
                .ConfigureLogging(builder =>
                {
                    builder.SetMinimumLevel(LogLevel.Debug);
                })
                .Build();

            host.Run();
        }

        public void Dispose()
        {
            Console.WriteLine("ClassLibrary1.Class1 instance was disposed");
        }
    }
}

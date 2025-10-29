using System;
using System.IO;
using System.Reflection;
using System.Threading;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDisposable instance = null;
            try
            {
                var classLibraryPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "ClassLibrary1", "ClassLibrary1.dll"));
                if (File.Exists(classLibraryPath))
                {
                    var assembly = Assembly.LoadFrom(classLibraryPath);
                    var class1Type = assembly.GetType("ClassLibrary1.Class1", true, false);
                    instance = (IDisposable)Activator.CreateInstance(class1Type);

                    Console.WriteLine("ClassLibrary1.Class1 instance was created");
                    Thread.Sleep(500);
                    instance?.Dispose();
                }
                else
                    Console.WriteLine($"{classLibraryPath} doesn't exist");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Couldn't create ClassLibrary1.Class1 instance, constructor thrown an exception: {e}");
            }

            Console.ReadKey();
        }
    }
}

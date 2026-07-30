using System.IO;

using Thruster.IoC;

namespace TestThruster
{
    [Application("Test App")]
    internal class App
    {

        public string Version { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Applications.Run<App>();
            Console.WriteLine(
                AppDomain.CurrentDomain.BaseDirectory
                );
        }
    }
}

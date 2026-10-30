using System;
using System.ServiceModel;
using SushiGo.Services;

namespace SushiGo.Host
{
    public static class Program
    {
        public static void Main()
        {
            using (ServiceHost host = new ServiceHost(typeof(SushiGoService)))
            {
                host.Open();
                Console.WriteLine("SushiGo server running. Press Enter to stop.");
                Console.ReadLine();
            }
        }
    }
}
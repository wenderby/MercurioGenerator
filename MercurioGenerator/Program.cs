using System;
using System.ServiceProcess;

namespace MercurioGenerator
{
    static class Program
    {
        static void Main()
        {
            if (Environment.UserInteractive)
            {
                string[] args = { "" };
                MercurioGenerator mercurioGenerator = new MercurioGenerator();
                mercurioGenerator.TestStartupAndStop(args);
            }
            else
            {
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[]
                {
                new MercurioGenerator()
                };
                ServiceBase.Run(ServicesToRun);
            }
        }
    }
}

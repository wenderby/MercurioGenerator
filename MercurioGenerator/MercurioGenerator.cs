using System;
using System.ServiceProcess;
using System.Threading;
using MercurioGenerator.Classes;

namespace MercurioGenerator
{
    public partial class MercurioGenerator : ServiceBase
    {
        Generator ClaseGenerator;
        Thread ThreadGenerator;

        public MercurioGenerator()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            Thread.Sleep(15000);
            LogHelper.LogError(string.Empty, string.Empty,"Se va a iniciar servicio", "OnStart", null);

            ClaseGenerator = new Generator(); //creamos instancia de la clase
            ClaseGenerator.Control(true); //habilitamos el proceso
            ThreadGenerator = new Thread(ClaseGenerator.Run); //creamos un thread
            ThreadGenerator.Start(); //arrancamos el thread

            LogHelper.LogError(string.Empty, string.Empty,"Servicio iniciado", "OnStart", null);
        }

        protected override void OnStop()
        {
            LogHelper.LogError(string.Empty, string.Empty,"Se va a detener el servicio", "OnStop", null);

            ClaseGenerator.Control(false); //deshabilitamos el proceso
            ThreadGenerator.Join(new TimeSpan(0, 0, 15)); //detenemos el thread (se le da tiempo que termine el ultimo ciclo)

            LogHelper.LogError(string.Empty, string.Empty,"Servicio detenido", "OnStop", null);
        }

        internal void TestStartupAndStop(string[] args)
        {
            this.OnStart(args);
            Console.ReadLine();
            this.OnStop();
        }

        public bool TestStartup(string[] args)
        {
            this.OnStart(args);
            this.OnStop();
            return true;
        }
    }
}

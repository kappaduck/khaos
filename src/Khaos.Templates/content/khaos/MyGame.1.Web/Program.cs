using MyGame._1;
using System.Runtime.Versioning;

// This project runs only in a browser
[assembly: SupportedOSPlatform("browser")]

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

using MyGame._1;
#if (platform == "browser")
using System.Runtime.Versioning;

// This project runs only in a browser
[assembly: SupportedOSPlatform("browser")]
#endif

return KhaosApplication.CreateBuilder(args)
                       .Build<Game>()
                       .Run();

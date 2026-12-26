using System.Runtime.Versioning;
using CivClone;
using MonoGame.Runtime.Browser.WebGL2;

[assembly: SupportedOSPlatform("browser")]

await BrowserGame.RunAsync(new Game());

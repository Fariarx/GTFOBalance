## Build

Use the .NET 8 SDK with the .NET 6 targeting pack. Run GTFO with BepInEx and GTFO API once to generate the interop libraries. From the repository root in PowerShell, replace the example path with the BepInEx folder of that installation.

~~~powershell
dotnet test tests -c Release
dotnet build src -c Release "-p:BepInEx=D:\SteamLibrary\steamapps\common\GTFO\BepInEx"
~~~

The plugin is src/bin/Release/net6.0/GTFOBalance.dll. Only this file goes in BepInEx/plugins. Game assemblies and external dependencies are not included. The MIT license covers this repository's own code.

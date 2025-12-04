using CivAssembly.Engine;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddCanvasEngine();

await builder.Build().RunAsync();

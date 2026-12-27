using App;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Inventory>("#app");
builder.Services.AddRadzenComponents();
await builder.Build().RunAsync();

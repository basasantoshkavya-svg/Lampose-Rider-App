//using Lampose_Rider;
//using Lampose_Rider.Services;
//using Microsoft.AspNetCore.Components.Web;
//using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

//var builder = WebAssemblyHostBuilder.CreateDefault(args);
//builder.RootComponents.Add<App>("#app");
//builder.RootComponents.Add<HeadOutlet>("head::after");

//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

//await builder.Build().RunAsync();



using Blazored.LocalStorage;
using Blazored.Toast;
using Lampose_Rider;
using Lampose_Rider.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Partner_app.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<IRiderServices, RiderServices>();
builder.Services.AddScoped<ILoginServices, LoginServices>();
builder.Services.AddScoped<IOrderMasterServices, OrderMasterServices>();
builder.Services.AddScoped<IBankDetaiServices, BankDetailsServices>();
builder.Services.AddScoped<IRiderResponseServices, RiderResponseServices>();
builder.Services.AddScoped<IRestaurantUserServices, RestaurantUserServices>();
builder.Services.AddScoped<IPaymentServices, PaymentServices>();
builder.Services.AddScoped<IFirebaseStorageService, FirebaseStorageService>();
builder.Services.AddBlazoredToast();
builder.Services.AddScoped<FirebaseRealtimeService>();


builder.Services.AddSingleton<AppState>();
await builder.Build().RunAsync();





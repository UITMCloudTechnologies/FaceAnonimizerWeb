using Azure.Messaging.ServiceBus;
using FaceAnonimizer.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Azure.Cosmos;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
    });

var accountEndpoint = builder.Configuration["CosmosDb:AccountEndpoint"];
var authKeyOrResourceToken = builder.Configuration["CosmosDb:AccountKey"];
var cosmosClient = new CosmosClient(
    accountEndpoint,
    authKeyOrResourceToken);

builder.Services.AddSingleton(_ =>
    new UserCosmosDbService(
        cosmosClient,
        builder.Configuration["CosmosDb:DatabaseId"],
        builder.Configuration["CosmosDb:UserContainerId"]));

builder.Services.AddSingleton(_ =>
    new AnonimizationCosmosDbService(
        cosmosClient,
        builder.Configuration["CosmosDb:DatabaseId"],
        builder.Configuration["CosmosDb:AnonimizationContainerId"]));

var serviceBusClient = new ServiceBusClient(builder.Configuration["ServiceBus:ConnectionString"]);
var queueName = builder.Configuration["ServiceBus:QueueName"];

builder.Services.AddSingleton(serviceBusClient);
builder.Services.AddSingleton(new ServiceBusQueueService(serviceBusClient, queueName));

builder.Services.AddSingleton<IBlobStorageReaderService>(s =>
    new BlobStorageReaderService(
        s.GetRequiredService<IConfiguration>()["BlobStorage:ConnectionString"],
        s.GetRequiredService<IConfiguration>()["BlobStorage:CompletedContainer"]));

builder.Services.AddSingleton<IBlobStorageWriterService>(s =>
    new BlobStorageWriterService(
        s.GetRequiredService<IConfiguration>()["BlobStorage:ConnectionString"],
        s.GetRequiredService<IConfiguration>()["BlobStorage:RequestedContainer"]));

builder.Services.AddControllersWithViews();
builder.Services.AddSession();
var app = builder.Build();
app.UseSession();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

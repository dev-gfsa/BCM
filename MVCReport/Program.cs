using Autofac;
using Autofac.Extensions.DependencyInjection;
using DinkToPdf.Contracts;
using DinkToPdf;
using Logix.Application.Common;
using Logix.Application.Extensions;
using Logix.Application.Helpers;
using Logix.Infrastructure.Extensions;

using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using Microsoft.Extensions.FileProviders;
using System.Text.Json;
using Microsoft.AspNetCore.ResponseCompression;
using DevExpress.XtraReports.Web.Extensions;
using Logix.MVC.Reports;
using DevExpress.CodeParser;
using Logix.Application.Services;

//using QuestPDF.Drawing;

QuestPDF.Settings.License = LicenseType.Community;
//FontManager.RegisterFont(new FileStream("wwwroot/fonts/NotoNaskhArabic-Bold.ttf", FileMode.Open));
//FontManager.RegisterFont(new FileStream("wwwroot/fonts/NotoNaskhArabic-Regular.ttf", FileMode.Open));

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews(
    options =>
    {
        
    })
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization();

// Add HTTP Client
builder.Services.AddHttpClient();

// Add Application and Infrastructure dependencies
builder.Services.AddApplication();
var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
builder.Services.AddPresistence(configuration);

// Set up Autofac
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{
    builder.RegisterModule(new Logix.Application.DI.MainModule());
    builder.RegisterModule(new Logix.Infrastructure.DI.MainModule());
});

// Register Scoped Services

builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

builder.Services.AddTransient<ISessionHelper, SessionHelper>();

// Register Application Layer Helpers
builder.Services.AddTransient<ISysConfigurationAppHelper, SysConfigurationAppHelper>();


// Logging Configuration
builder.Logging.ClearProviders();
builder.Logging.AddConsole(options => { options.LogToStandardErrorThreshold = LogLevel.Warning; options.IncludeScopes = true; });
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);

// data that reurn from api in CamelCase policy like this 'camelCase'
builder.Services.AddControllersWithViews().AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase);

// DevExpress
builder.Services.AddDevExpressControls();
builder.Services.AddMvc();
builder.Services.ConfigureReportingServices(c =>
{
    c.ConfigureWebDocumentViewer(cv =>
    {
        cv.UseCachedReportSourceBuilder();
    });
});


// Build the application
var app = builder.Build();

// Configure Localization Service
var localizationService = app.Services.GetService<ILocalizationService>();
localizationService.ConfigureLocalization(app);

// HTTP request pipeline configuration
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
}

// Static Files and Routing
app.UseStaticFiles();
app.UseRouting();

// CORS Policy
app.UseCors(options =>
{
    options.AllowAnyOrigin();
    options.AllowAnyMethod();
    options.AllowAnyHeader();
});

// Session Handling
app.UseSession();


// DevExpress
app.UseDevExpressControls();


// MVC Endpoints
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.UseRequestLocalization();


// Area Routing (if using areas in MVC)
app.MapControllerRoute(
    name: "MyArea",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


// Run the application
app.Run();
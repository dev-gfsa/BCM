using Autofac;
using Autofac.Extensions.DependencyInjection;
using DinkToPdf;
using DinkToPdf.Contracts;
using Logix.API.Helpers;
using Logix.Application.Common;
using Logix.Application.Extensions;
using Logix.Application.Helpers;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Services;
using Logix.Infrastructure.Extensions;
using Logix.Infrastructure.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.OpenApi.Models;
using Serilog;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApplication();


//var configration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
//builder.Services.AddPresistence(configration);
//builder.Host.UseSerilog((context, services, configuration) => configuration
//    .ReadFrom.Configuration(context.Configuration) // ﬁ—«¡… «·≈⁄œ«œ«  „‰ appsettings.json
//    .WriteTo.Console() //  ”ÃÌ· ›Ì ÊÕœ… «· Õﬂ„
//    .WriteTo.MSSqlServer( //  ”ÃÌ· ›Ì ﬁ«⁄œ… «·»Ì«‰« 
//        connectionString: context.Configuration.GetConnectionString("LogixLocal"),
//        sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions
//        {
//            TableName = "Logs", // «”„ «·ÃœÊ·
//            AutoCreateSqlTable = true // ≈‰‘«¡ «·ÃœÊ·  ·ﬁ«∆Ì« ≈–« ·„ Ìﬂ‰ „ÊÃÊœ«
//        })
//);

var configration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
builder.Services.AddPresistence(configration);
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration) // ﬁ—«¡… «·≈⁄œ«œ«  „‰ appsettings.json
    .WriteTo.Console() //  ”ÃÌ· ›Ì ÊÕœ… «· Õﬂ„
    .WriteTo.MSSqlServer( //  ”ÃÌ· ›Ì ﬁ«⁄œ… «·»Ì«‰« 
        connectionString: context.Configuration.GetConnectionString("LogixLocal"),
        sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions
        {
            TableName = "Logs", // «”„ «·ÃœÊ·
            AutoCreateSqlTable = true // ≈‰‘«¡ «·ÃœÊ·  ·ﬁ«∆Ì« ≈–« ·„ Ìﬂ‰ „ÊÃÊœ«
        })
);



builder.Services.AddAuthorization();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Logix BCM API",
        Version = "v1",
        Description = "BCM API Services.",
        Contact = new OpenApiContact
        {
            Name = "Logix BCM Contact"
        },
    });

    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] {}
                }
            });
});

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

// Call ConfigureContainer on the Host sub property 
builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
{

    // ================= Application =======================
    builder.RegisterModule(new Logix.Application.DI.MainModule());

    // ====================== Infrastrucure ==========================
    builder.RegisterModule(new Logix.Infrastructure.DI.MainModule());



});
// ================== Helpers Registeration ===================================
builder.Services.AddScoped<IDDListHelper, DDListHelper>();
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
builder.Services.AddScoped<IApiDDLHelper, ApiDDLHelper>();
////builder.Services.AddScoped<IFilesHelper, FilesHelper>();
builder.Services.AddTransient<ISessionHelper, SessionHelper>();
builder.Services.AddTransient<IPermissionHelper, PermissionHelper>();
builder.Services.AddTransient<ISysConfigurationHelper, SysConfigurationHelper>();
builder.Services.AddTransient<IScreenPropertiesHelper, ScreenPropertiesHelper>();

// ==================Application Layer Helpers Registeration ===================================
builder.Services.AddTransient<ISysConfigurationAppHelper, SysConfigurationAppHelper>();
builder.Logging.ClearProviders();
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Warning;
    options.IncludeScopes = true;
});
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDistributedMemoryCache(); // Replace with the appropriate distributed cache implementation if needed

var app = builder.Build();

var localizationService = app.Services.GetService<ILocalizationService>();
localizationService.ConfigureLocalization(app);
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseCors(x => x
       .AllowAnyOrigin()
       .AllowAnyMethod()
       .AllowAnyHeader());
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseCors(x => x
       .AllowAnyOrigin()
       .AllowAnyMethod()
       .AllowAnyHeader());
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseSwagger();
app.UseSwaggerUI();
app.UseMiddleware<SessionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.UseSerilogRequestLogging(); // Add Serilog request logging middleware
app.UseRequestLocalization();
app.MapControllers();
app.Run();









//using Autofac;
//using Autofac.Extensions.DependencyInjection;
//using DinkToPdf;
//using DinkToPdf.Contracts;
//using Logix.API.Helpers;
//using Logix.Application.Common;
//using Logix.Application.Extensions;
//using Logix.Application.Helpers;
//using Logix.Infrastructure.Extensions;
//using Microsoft.OpenApi.Models;
//using Serilog;

//var builder = WebApplication.CreateBuilder(args);

//// ≈⁄œ«œ Serilog
//builder.Host.UseSerilog((context, services, configuration) => configuration
//    .ReadFrom.Configuration(context.Configuration) // ﬁ—«¡… «·≈⁄œ«œ«  „‰ appsettings.json
//    .WriteTo.Console() //  ”ÃÌ· ›Ì ÊÕœ… «· Õﬂ„
//    .WriteTo.MSSqlServer( //  ”ÃÌ· ›Ì ﬁ«⁄œ… «·»Ì«‰« 
//        connectionString: context.Configuration.GetConnectionString("LogixLocal"),
//        sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions
//        {
//            TableName = "Logs", // «”„ «·ÃœÊ·
//            AutoCreateSqlTable = true // ≈‰‘«¡ «·ÃœÊ·  ·ﬁ«∆Ì« ≈–« ·„ Ìﬂ‰ „ÊÃÊœ«
//        })
//);

////  Õ„Ì· ≈⁄œ«œ«  «· ÿ»Ìﬁ
//builder.Services.AddApplication();
//var configration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
//builder.Services.AddPresistence(configration);
//builder.Services.AddAuthorization();
//builder.Services.AddSwaggerGen(c =>
//{
//    c.SwaggerDoc("v1", new OpenApiInfo
//    {
//        Title = "Logix BCM API",
//        Version = "v1",
//        Description = "BCM API Services.",
//        Contact = new OpenApiContact
//        {
//            Name = "Logix BCM Contact"
//        },
//    });

//    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
//    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//    {
//        Name = "Authorization",
//        Type = SecuritySchemeType.ApiKey,
//        Scheme = "Bearer",
//        BearerFormat = "JWT",
//        In = ParameterLocation.Header,
//        Description = "JWT Authorization header using the Bearer scheme."
//    });

//    c.AddSecurityRequirement(new OpenApiSecurityRequirement
//    {
//        {
//            new OpenApiSecurityScheme
//            {
//                Reference = new OpenApiReference
//                {
//                    Type = ReferenceType.SecurityScheme,
//                    Id = "Bearer"
//                }
//            },
//            new string[] {}
//        }
//    });
//});

//builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

////  ﬂÊÌ‰ Autofac ··Õ«ÊÌ« 
//builder.Host.ConfigureContainer<ContainerBuilder>(builder =>
//{
//    builder.RegisterModule(new Logix.Application.DI.MainModule());
//    builder.RegisterModule(new Logix.Infrastructure.DI.MainModule());
//});

////  ”ÃÌ· «·Œœ„«  ›Ì «·Õ«ÊÌ…
//builder.Services.AddScoped<IDDListHelper, DDListHelper>();
//builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
//builder.Services.AddScoped<IApiDDLHelper, ApiDDLHelper>();
//builder.Services.AddTransient<ISessionHelper, SessionHelper>();
//builder.Services.AddTransient<IPermissionHelper, PermissionHelper>();
//builder.Services.AddTransient<ISysConfigurationHelper, SysConfigurationHelper>();
//builder.Services.AddTransient<IScreenPropertiesHelper, ScreenPropertiesHelper>();
//builder.Services.AddTransient<ISysConfigurationAppHelper, SysConfigurationAppHelper>();

////  ﬂÊÌ‰ ‰Ÿ«„ «·”Ã·« 
//builder.Logging.ClearProviders();
//builder.Logging.AddConsole(options =>
//{
//    options.LogToStandardErrorThreshold = LogLevel.Warning;
//    options.IncludeScopes = true;
//});
//builder.Logging.AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Warning);

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddDistributedMemoryCache();

//var app = builder.Build();

//var localizationService = app.Services.GetService<ILocalizationService>();
//localizationService.ConfigureLocalization(app);

////  ﬂÊÌ‰ «·‹ Middleware
//if (app.Environment.IsDevelopment())
//{
//    app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
//    app.UseDeveloperExceptionPage();
//}
//else
//{
//    app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
//    app.UseExceptionHandler("/Home/Error");
//}

//app.UseStaticFiles();
//app.UseRouting();
//app.UseSession();
//app.UseSwagger();
//app.UseSwaggerUI();
//app.UseMiddleware<SessionMiddleware>();
//app.UseAuthentication();
//app.UseAuthorization();
//app.UseRequestLocalization();
//app.MapControllers();
//app.Run();
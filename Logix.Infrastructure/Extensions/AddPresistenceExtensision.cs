using System.Globalization;
using Logix.Application.Common;
using Logix.Infrastructure.Localization;
using Logix.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Internal;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Extensions;

namespace Logix.Infrastructure.Extensions
{
    public static class AddPresistenceExtensision
    {
        public static IServiceCollection AddPresistence(this IServiceCollection services, IConfiguration configuration)
        {
            /* services.AddControllersWithViews()
             .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
             .AddDataAnnotationsLocalization();*/
            services.AddDbContext<DbContexts.ApplicationDbContext>(op =>
            {
                op.UseSqlServer(configuration.GetConnectionString("LogixLocal"));
                op.EnableSensitiveDataLogging();
            }
            );

            /*            services.AddIdentity<SysUser, IdentityRole<long>>(
                            options =>
                            {
                                options.Password.RequireUppercase = false;
                                options.Password.RequireLowercase = false;
                                options.Password.RequiredUniqueChars = 0;
                                options.Password.RequireDigit = false;
                                options.Password.RequiredLength = 4;
                            }
                            ).AddEntityFrameworkStores<ApplicationDbContext>();*/

            services.AddLocalization(options => options.ResourcesPath = "Resources");
            //services.AddLocalization(options => options.ResourcesPath = "Resources.Main");
            services.AddHttpContextAccessor();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
            });




            services.Configure<RequestLocalizationOptions>(options =>
            {
                var supportedCultures = new List<CultureInfo>
            {
                new CultureInfo("ar-SA"),
                new CultureInfo("en-US"),
                //new CultureInfo("ar-YE"),
                // Add other supported cultures here...
            };

                var cookieProvider = new CookieRequestCultureProvider
                {
                    CookieName = "culture"
                };

                options.DefaultRequestCulture = new RequestCulture("en-US", "en-US");
                options.SupportedCultures = supportedCultures;
                options.SupportedUICultures = supportedCultures;
                options.RequestCultureProviders.Insert(0, cookieProvider);

                /* var formattingOptions = new NumberFormatInfo
                 {
                     NumberDecimalSeparator = ".",
                     NumberGroupSeparator = ","
                 };
                 CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator = formattingOptions.NumberDecimalSeparator;
                 CultureInfo.CurrentUICulture.NumberFormat = formattingOptions;*/
            });
            services.AddSingleton<ILocalizationService, LocalizationService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            /*services.AddIdentity<SysUser, IdentityRole<long>>(bulder =>
            {
                bulder.User.RequireUniqueEmail = false;
                bulder.Password.RequireLowercase = false;
                bulder.Password.RequireDigit = false;
                bulder.Password.RequiredUniqueChars = 0;
                bulder.Password.RequireUppercase = false;
                bulder.Password.RequireNonAlphanumeric = false;
                bulder.Password.RequiredLength = 4;
            }).AddSignInManager().AddDefaultTokenProviders().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options =>
            {
                // Cookie settings
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(360);

                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.SlidingExpiration = true;
            });*/
            // services.AddAuthentication(op => op.DefaultSignInScheme = "defaultSchema");

            services.TryAddSingleton<ISystemClock, SystemClock>();

            WhatsAppBusinessCloudApiConfig whatsAppConfig = new WhatsAppBusinessCloudApiConfig();
            whatsAppConfig.WhatsAppBusinessPhoneNumberId = configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["WhatsAppBusinessPhoneNumberId"];
            whatsAppConfig.WhatsAppBusinessAccountId = configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["WhatsAppBusinessAccountId"];
            whatsAppConfig.WhatsAppBusinessId = configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["WhatsAppBusinessId"];
            whatsAppConfig.AccessToken = configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["AccessToken"];

            services.AddWhatsAppBusinessCloudApiService(whatsAppConfig);





            return services;

        }
    }
}

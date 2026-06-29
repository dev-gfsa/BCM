using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Extensions;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Domain.ACC;
using Logix.Domain.Main;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Concurrent;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Logix.MVC.Helpers
{
    public class SessionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMainServiceManager serviceManager;
        private readonly IConfiguration configuration;
        private readonly IAuthService authService;
        private readonly ISysConfigurationHelper configurationHelper;
       // private readonly RequestDelegate _next;
        private readonly ConcurrentQueue<HttpContext> _requestQueue;
        private readonly SemaphoreSlim _semaphore;

        public SessionMiddleware(RequestDelegate next,
            IMainServiceManager serviceManager,
            IConfiguration configuration,
            IAuthService authService,
            ISysConfigurationHelper configurationHelper
            )
        {
            _next = next;
            this.serviceManager = serviceManager;
            this.configuration = configuration;
            this.authService = authService;
            this.configurationHelper = configurationHelper;
           // _next = next;
            _requestQueue = new ConcurrentQueue<HttpContext>();
            _semaphore = new SemaphoreSlim(1);
        }

        public string checkApiToken(HttpContext context)
        {
            var temp = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJVc2VybmFtZSI6ImFkbWluIiwiRnVsbE5hbWUiOiLYp9it2YXYryDYqNmGINis2KfYsSDYp9mE2YTZhyDYp9mE2K3Yp9ix2KvZiiIsIkVtcENvZGUiOiIxIiwiRW1wSWQiOiIyMyIsIkdyb3VwSWQiOiIxIiwiVXNlcklkIjoiMSIsIkRlcHRJZCI6IjMiLCJCcmFuY2hlcyI6IjEsMiwzLDQsNSw2LDcsOCw5LDExLDEyLDEzIiwiQnJhbmNoSWQiOiIxIiwiTG9jYXRpb24iOiI5IiwiRmFjaWxpdHlJZCI6IjEiLCJGaW5ZZWFyIjoiMjIiLCJQZXJpb2RJZCI6IjM1IiwiTGFuZ3VhZ2UiOiIxIiwiZXhwIjoxNzMxOTkwMTg1fQ.z4rg1XjBsN-fOHSPI98W6SzPt9h_scZybyoM2IpZ3bY";
            //return temp;
            string token = string.Empty;
            var chk = context.Request.Headers.TryGetValue("Authorization", out var values);
            if (chk)
            {
                token = values.FirstOrDefault() ?? "";
            }
            token = token.Replace("Bearer ", "");
            return token;
        }

        public string checkToken(HttpContext context)
        {

            string token = string.Empty;
           var chk = context.Request.Query.TryGetValue("jwt", out var values);
            if (chk)
            {
                token = values.FirstOrDefault()??"";
            }

            return token;
             
        }

        public async Task<bool> validateApiToken(string tkn, HttpContext context)
        {

            try
            {
                var integrationConfig = configuration.GetSection("IntegrationConfig");
                /*var secret = integrationConfig.GetValue<string>("IntegrationTokenKey");
                var oldBaseUrl = integrationConfig.GetValue<string>("OldBaseUrl");
                var coreBaseUrl = integrationConfig.GetValue<string>("CoreBaseUrl");*/

                var secret = await configurationHelper.GetValue(265, 1);
                var oldBaseUrl = await configurationHelper.GetValue(266, 1);
                var coreBaseUrl = await configurationHelper.GetValue(267, 1);

                //var issuer = integrationConfig.GetValue<string>("Issuer");
                //var audiance = integrationConfig.GetValue<string>("Audience");
                var key = Encoding.UTF8.GetBytes(secret);
                string tokenString = tkn;
                var tokenHandler = new JwtSecurityTokenHandler();
                //var key = Encoding.UTF8.GetBytes("hdb32wsjmncghtjkmdlket54edw3uizp"); // Replace with your own secret key
                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidIssuer = oldBaseUrl,
                    ValidateAudience = false,
                    ValidAudience = coreBaseUrl,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateLifetime = true,
                };



                var session = context.Session;
                var claimsPrincipal = tokenHandler.ValidateToken(tokenString, tokenValidationParameters, out var validatedToken);
               // var cl = claimsPrincipal.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault();
                //var username = "admin";// claimsPrincipal.Identity.Name;
               // var password = "123456"; // cl.Value;
                var username = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "Username").Value ?? "";
                var userId = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "UserId").Value ?? "";
                var empId = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "EmpId").Value ?? "";
                var groupId = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "GroupId").Value ?? "";
                var facilityId = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "FacilityId").Value ?? "";
                var finYear = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "FinYear").Value ?? "";
                var periodId = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "PeriodId").Value ?? "";
                var language = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "Language").Value ?? "";
                var branches = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "Branches").Value ?? "";
               // var oldUrl = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "facilityId").Value ?? "";
               // var coreUrl = claimsPrincipal.Claims.FirstOrDefault(c => c.Type == "facilityId").Value ?? "";


                session.AddData<long>("UserId", long.Parse(userId));
                session.AddData<int>("EmpId", int.Parse(empId));
                session.AddData<int>("GroupId", int.Parse(groupId));
                session.AddData<long>("FacilityId", long.Parse(facilityId));
                session.AddData<long>("FinYear", long.Parse(finYear));
                session.AddData<long>("PeriodId", long.Parse(finYear));
                session.AddData<int>("Language", int.Parse(language));
                session.AddData<string>("OldBaseUrl", oldBaseUrl);
                session.AddData<string>("CoreBaseUrl", coreBaseUrl);
                session.AddData<string>("Branches", branches);

                var currentUser = await authService.GetByName(username);
                if(currentUser.Succeeded && currentUser.Data != null)
                {
                    session.AddData<SysUser>("user", currentUser.Data);
                    return true;
                }

                
                /*if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(facilityId))
                {
                    var result = await authService.Login(new LoginDto { UserName = username, Password = password, FacilityId = long.Parse(facilityId), RememberMe = false });
                    if (result.Succeeded)
                    {
                        var getUser = await authService.GetByName(username);

                        if (getUser.Succeeded)
                        {
                            var currentUser = getUser.Data;
                            session.AddData<SysUser>("user", currentUser);
                            session.AddData<SysUser>("user", currentUser);

                            long currFinYear = 0;
                            session.AddData<long>("finYear", currFinYear);
                            var getFinYears = await serviceManager.SysSystemService.GetFinancialYears();
                            if (getFinYears.Succeeded && getFinYears.Data.Any())
                            {
                                currFinYear = getFinYears.Data.Where(n => n.FacilityId == currentUser.FacilityId && n.IsDeleted == false).Last().FinYear;
                                session.AddData<long>("finYear", currFinYear);

                            }
                            var getLang = CultureInfo.CurrentCulture.Name;
                            var currLang = 1;
                            if (getLang.StartsWith("ar"))
                            {
                                currLang = 1;
                                session.AddData<int>("language", 1);
                            }
                            else
                            {
                                currLang = 2;
                                session.AddData<int>("language", 2);
                            }

                            long currFacilityId = 0;
                            var getFacilities = await serviceManager.SysSystemService.GetFacilities();
                            if (getFacilities.Succeeded)
                            {
                                var facility = getFacilities.Data.Where(f => f.FacilityId == long.Parse(facilityId)).FirstOrDefault();
                                if (facility != null)
                                {
                                    currFacilityId = facility.FacilityId;
                                    session.AddData<AccFacilitiesVw>("facility", facility);
                                }
                            }

                            int groupId = 0;

                            if (!string.IsNullOrEmpty(currentUser.GroupsId))
                            {
                                var hasGroup = int.TryParse(currentUser.GroupsId, out groupId);
                            }


                            // sessionHelper.SetMainData(currentUser.Id, groupId, currFacilityId, currFinYear, currLang);
                            session.AddData<long>("UserId", currentUser.Id);
                            session.AddData<int>("EmpId", currentUser.EmpId ?? 0);
                            session.AddData<int>("GroupId", groupId);
                            session.AddData<long>("FacilityId", currFacilityId);
                            session.AddData<long>("FinYear", currFinYear);
                            session.AddData<int>("Language", currLang);
                            session.AddData<string>("OldBaseUrl", oldBaseUrl);
                            session.AddData<string>("CoreBaseUrl", coreBaseUrl);

                            return true;
                        }
                    }
                    else
                    {
                        // foreach(var er in result.)

                        return false;
                    }
                }*/
                return false;
            }
            catch (SecurityTokenException exp)
            {
                // Handle invalid token
                //return RedirectToAction("Index", "Error"); // Change as needed
                return false;
            }

            catch (Exception ex)
            {
                // Handle invalid token
                //return RedirectToAction("Index", "Error"); // Change as needed
                return false;
            }
        }
        public async Task<bool> validateToken(string tkn, HttpContext context)
        {
            
            try
            {
                var integrationConfig = configuration.GetSection("IntegrationConfig");
                /*var secret = integrationConfig.GetValue<string>("IntegrationTokenKey");
                var oldBaseUrl = integrationConfig.GetValue<string>("OldBaseUrl");
                var coreBaseUrl = integrationConfig.GetValue<string>("CoreBaseUrl");*/

                var secret = await configurationHelper.GetValue(265, 1);
                var oldBaseUrl = await configurationHelper.GetValue(266, 1);
                var coreBaseUrl = await configurationHelper.GetValue(267, 1);

                //var issuer = integrationConfig.GetValue<string>("Issuer");
                //var audiance = integrationConfig.GetValue<string>("Audience");
                var key = Encoding.UTF8.GetBytes(secret);
                string tokenString = tkn;
                var tokenHandler = new JwtSecurityTokenHandler();
                //var key = Encoding.UTF8.GetBytes("hdb32wsjmncghtjkmdlket54edw3uizp"); // Replace with your own secret key
                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = oldBaseUrl,
                    ValidateAudience = true,
                    ValidAudience = coreBaseUrl,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateLifetime = true,
                };



                var session = context.Session;
                var claimsPrincipal = tokenHandler.ValidateToken(tokenString, tokenValidationParameters, out var validatedToken);
                var cl = claimsPrincipal.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).FirstOrDefault();
                var username = claimsPrincipal.Identity.Name;
                var password = cl.Value;
                var facilityId = claimsPrincipal.Claims.FirstOrDefault(c=>c.Type == "facilityId").Value??"";
                if(!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(facilityId))
                {
                    var result = await authService.Login(new LoginDto { UserName= username, Password= password, FacilityId= long.Parse(facilityId),RememberMe=false});
                    if (result.Succeeded)
                    {
                        var getUser = await authService.GetByName(username);

                        if (getUser.Succeeded)
                        {
                            var currentUser = getUser.Data;
                            session.AddData<SysUser>("user", currentUser);
                            session.AddData<SysUser>("user", currentUser);

                            long currFinYear = 0;
                            session.AddData<long>("finYear", currFinYear);
                            var getFinYears = await serviceManager.SysSystemService.GetFinancialYears(currentUser.FacilityId??0);
                            if (getFinYears.Succeeded && getFinYears.Data.Any())
                            {
                                currFinYear = getFinYears.Data.Where(n => n.FacilityId == currentUser.FacilityId && n.IsDeleted == false).Last().FinYear;
                                session.AddData<long>("finYear", currFinYear);

                            }
                            var getLang = CultureInfo.CurrentCulture.Name;
                            var currLang = 1;
                            if (getLang.StartsWith("ar"))
                            {
                                currLang = 1;
                                session.AddData<int>("language", 1);
                            }
                            else
                            {
                                currLang = 2;
                                session.AddData<int>("language", 2);
                            }

                            long currFacilityId = 0;
                            var getFacilities = await serviceManager.SysSystemService.GetFacilities();
                            if (getFacilities.Succeeded)
                            {
                                var facility = getFacilities.Data.Where(f => f.FacilityId == long.Parse(facilityId)).FirstOrDefault();
                                if (facility != null)
                                {
                                    currFacilityId = facility.FacilityId;
                                    session.AddData<AccFacilitiesVw>("facility", facility);
                                }
                            }

                            int groupId = 0;

                            if (!string.IsNullOrEmpty(currentUser.GroupsId))
                            {
                                var hasGroup = int.TryParse(currentUser.GroupsId, out groupId);
                            }


                            // sessionHelper.SetMainData(currentUser.Id, groupId, currFacilityId, currFinYear, currLang);
                            session.AddData<long>("UserId", currentUser.Id);
                            session.AddData<int>("EmpId", currentUser.EmpId??0);
                            session.AddData<int>("GroupId", groupId);
                            session.AddData<long>("FacilityId", currFacilityId);
                            session.AddData<long>("FinYear", currFinYear);
                            session.AddData<int>("Language", currLang);
                            session.AddData<string>("OldBaseUrl", oldBaseUrl);
                            session.AddData<string>("CoreBaseUrl", coreBaseUrl);
                            session.AddData<string>("Branches", currentUser.BranchsId??"");

                            return true; 
                        }
                    }
                    else
                    {
                        // foreach(var er in result.)

                        return false;
                    }
                }

                return false;               
            }
            catch (SecurityTokenException exp)
            {
                // Handle invalid token
                //return RedirectToAction("Index", "Error"); // Change as needed
                return false;
            }

            catch(Exception ex)
            {
                // Handle invalid token
                //return RedirectToAction("Index", "Error"); // Change as needed
                return false;
            }
        }

        private async Task ProcessRequestAsync(HttpContext context, string token)
        {
            // Perform request processing asynchronously
            /*if (!context.Request.IsHttps)
            {
                // Redirect to the HTTPS equivalent URL
                var httpsUrl = $"https://{context.Request.Host}{context.Request.Path}{context.Request.QueryString}";
                context.Response.Redirect(httpsUrl);
                return;
            }*/
            if (context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
            {
                //await Task.Run(() => _next(context));
                var api = checkApiToken(context);
                var session = context.Session;

                if (!string.IsNullOrEmpty(api))
                {
                    if (api == session.GetString("currentApiToken"))
                    {

                    }
                    else
                    {
                        session.SetString("currentApiToken", api);
                        var authenticated = await validateApiToken(api, context);
                    }

                    /*if (!authenticated)
                    {
                        *//*context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        return;*//*
                    }*/
                }
                /*else if (!context.Request.Path.Equals(ApiConfig.ApiLoginUrl, StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }*/

                // Check if session middleware is available
                //var session = context.Session;
                if (session == null && !context.Request.Path.StartsWithSegments(ApiConfig.ApiAuthUrl, StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }
                var user = session.GetData<SysUser>("user");
                if (user == null && !context.Request.Path.StartsWithSegments(ApiConfig.ApiAuthUrl, StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }
            }
            else
            {
                var t = checkToken(context);
                if (!string.IsNullOrEmpty(t))
                {
                    var authenticated = await validateToken(t, context);
                    if (authenticated)
                    {
                        //await _next(context);
                    }
                }

                // Check if session middleware is available
                var session = context.Session;
                if (session == null && !context.Request.Path.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase))
                {
                    // Redirect to the login view if session is not available
                    context.Response.Redirect("/Account/Login");
                    return;
                }
                var user = session.GetData<SysUser>("user");
                if (user == null && !context.Request.Path.Equals("/Account/Login", StringComparison.OrdinalIgnoreCase))
                {
                    // Redirect to the login view if session is not available
                    context.Response.Redirect("/Account/Login");
                    return;
                }

            }

            // Call the next middleware in the pipeline
            await _next(context);
        }
        public async Task Invoke(HttpContext context)
        {
            //Console.WriteLine($"==: cuurent1 path: {context.Request.Path}");
           // Console.WriteLine($"==: cuurent2 path: {context.Request.Path}");

            // Retrieve the token from the request headers
            //string token = context.Request.Headers["Authorization"];

            // Enqueue the current request
            _requestQueue.Enqueue(context);

            // Acquire the semaphore to ensure exclusive access
            await _semaphore.WaitAsync();

            try
            {
                // Dequeue and process each request in a separate thread
                while (_requestQueue.TryDequeue(out var queuedContext))
                {
                    await ProcessRequestAsync(queuedContext, "");
                }
            }
            finally
            {
                // Release the semaphore to allow other requests to be processed
                _semaphore.Release();
            }
            // ====== this code used when publish to server ============
            /*if (!context.Request.IsHttps)
            {
                // Redirect to the HTTPS equivalent URL
                var httpsUrl = $"https://{context.Request.Host}{context.Request.Path}{context.Request.QueryString}";
                context.Response.Redirect(httpsUrl);
                return;
            }*/
            // Create a list to store the tasks
            /* var tasks = new List<Task>();

             // Process the first request asynchronously
             tasks.Add(ProcessRequestAsync(context, ""));

             // Process the second request asynchronously
             tasks.Add(ProcessRequestAsync(context, ""));

             // Await all tasks to complete
             await Task.WhenAll(tasks);*/

        }
    }
}

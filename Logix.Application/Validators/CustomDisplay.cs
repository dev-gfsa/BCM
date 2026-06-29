namespace Logix.Application.Validators
{
    using System;
    using System.ComponentModel;
    using Logix.Application.Common;
    using Microsoft.AspNetCore.Http;
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class CustomDisplayAttribute : DisplayNameAttribute
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string resource;

        public CustomDisplayAttribute(string displayName, string resource = "Common")
            : base(displayName)
        {
            _httpContextAccessor = new HttpContextAccessor();
            this.resource = resource;
        }

        public override string DisplayName
        {
            get
            {
                var httpContext = _httpContextAccessor.HttpContext;

                if (httpContext != null)
                {
                    var localization = httpContext.RequestServices.GetService(typeof(ILocalizationService)) as ILocalizationService;

                    if (localization != null)
                    {
                        var name = localization.GetLocalizedResource(base.DisplayName, resource);
                        return name;

                    }
                }

                return base.DisplayName;
            }
        }
    }
}

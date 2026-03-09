using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KycManagement.Filters
{
    public class AdminOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;

            // ✅ no-cache headers for admin pages
            var cache = filterContext.HttpContext.Response.Cache;
            cache.SetCacheability(HttpCacheability.NoCache);
            cache.SetNoStore();
            cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            cache.SetMaxAge(TimeSpan.Zero);

            if (session == null || session["IsAdmin"] == null)
            {
                filterContext.Result = new RedirectResult("~/Admin/Login");
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
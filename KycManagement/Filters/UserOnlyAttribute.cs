using System;
using System.Web;
using System.Web.Mvc;

namespace KycManagement.Filters
{
    public class UserOnlyAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // ✅ No cache 
            var cache = filterContext.HttpContext.Response.Cache;
            cache.SetCacheability(HttpCacheability.NoCache);
            cache.SetNoStore();
            cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

            // ✅ User session check
            var session = filterContext.HttpContext.Session;
            if (session == null || session["UserId"] == null)
            {
                filterContext.Result = new RedirectResult("~/User/Login");
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
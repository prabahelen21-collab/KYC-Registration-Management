using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KycManagement.Filters
{
    public class NoCacheAttribute : ActionFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            HttpCachePolicyBase cache = filterContext.HttpContext.Response.Cache;

            cache.SetCacheability(HttpCacheability.NoCache);
            cache.SetNoStore();
            cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            cache.SetMaxAge(TimeSpan.Zero);
            cache.AppendCacheExtension("must-revalidate, proxy-revalidate");

            base.OnResultExecuting(filterContext);
        }
    }
}
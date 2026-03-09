using KycManagement.Filters;
using System.Web;
using System.Web.Mvc;

namespace KycManagement
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());

            // ✅ No cache for entire MVC app
            filters.Add(new NoCacheAttribute());
        }
    }
}

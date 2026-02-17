using System.Web;
using System.Web.Mvc;

namespace SLD521_FA1_10242
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

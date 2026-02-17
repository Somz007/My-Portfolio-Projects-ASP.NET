using System.Web;
using System.Web.Mvc;

namespace SLD521_FA2_10242
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

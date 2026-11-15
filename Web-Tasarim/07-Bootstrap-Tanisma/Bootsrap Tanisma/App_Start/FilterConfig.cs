using System.Web;
using System.Web.Mvc;

namespace Bootsrap_Tanisma
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

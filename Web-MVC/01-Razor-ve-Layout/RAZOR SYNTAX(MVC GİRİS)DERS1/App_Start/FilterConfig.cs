using System.Web;
using System.Web.Mvc;

namespace RAZOR_SYNTAX_MVC_GİRİS_DERS1
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

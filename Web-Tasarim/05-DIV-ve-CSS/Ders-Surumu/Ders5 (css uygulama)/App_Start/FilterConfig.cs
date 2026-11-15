using System.Web;
using System.Web.Mvc;

namespace Ders5__css_uygulama_
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

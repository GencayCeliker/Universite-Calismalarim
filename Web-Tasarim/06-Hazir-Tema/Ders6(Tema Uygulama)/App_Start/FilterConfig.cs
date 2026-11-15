using System.Web;
using System.Web.Mvc;

namespace Ders6_Tema_Uygulama_
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

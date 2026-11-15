using System.Web;
using System.Web.Mvc;

namespace Ders3_Tablolar_ve_Listeleme
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}

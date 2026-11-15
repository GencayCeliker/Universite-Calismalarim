using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace razorsyntax.Controllers
{
    public class DefaultController : Controller
    {
        // GET: Default
        public ActionResult Index()
        {
            int a = 5;

            ViewBag.gonderilen = a;
            //--------------------------------
            int x = 8;
            int y = 9;
            int toplam = x + y;
            ViewBag.sonuc=toplam;
            //--------------------------------

            int z = 75;
            if (z%2==0)
            {
                ViewBag.a = "Çifttir";
            }
            else
            {
                ViewBag.a = "Tektir";
            }
            return View();
        }
    }
}
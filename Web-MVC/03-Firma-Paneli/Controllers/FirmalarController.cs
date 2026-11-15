using KarisikUygulama.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace KarisikUygulama.Controllers
{
    public class FirmalarController : Controller
    {
        // GET: Firmalar
        DBIstakikEntities db = new DBIstakikEntities();
        public ActionResult Index()
        {
            var firmalar = db.TBLFIRMA.ToList();
            return View(firmalar);
        }
    }
}
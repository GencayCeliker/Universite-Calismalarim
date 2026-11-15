using KarisikUygulama.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace KarisikUygulama.Controllers
{
    public class DefaultController : Controller
    {
        DBIstakikEntities db = new DBIstakikEntities();
        Class1 cs= new Class1();
        // GET: Default
        public ActionResult Index()
        { 
            int firmasayisi = db.TBLFIRMA.Count();
            ViewBag.fs = firmasayisi;

            ViewBag.us = db.TBLURUNLER.Count();
            ViewBag.ms = db.TBLMUSTERI.Count();
            ViewBag.ps= db.TBLPersonel.Count();
            cs.FirmaHareketleri = db.TBLFIRMAHAREKET.ToList();
            cs.Kasa = db.TBLKASA.ToList();
            cs.personel = db.TBLPersonel.ToList();
            cs.personelsehir = db.TBLPersonel.Select(y => y.DOGUMYERI).Distinct().ToList();

            return View(cs);
        }
    }
}
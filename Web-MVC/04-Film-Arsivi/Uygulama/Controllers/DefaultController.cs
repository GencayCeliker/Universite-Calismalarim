using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Uygulama.Models;

namespace Uygulama.Controllers
{
    public class DefaultController : Controller
    {
        DBFILMEntities db =new DBFILMEntities();
        // GET: Default
        public ActionResult Index()
        {//ogrenci listele
            var Film=db.TBLFILM.ToList();
            return View(Film);
        }
        
        public ActionResult YeniFilm(TBLFILM f)
        {
            TBLFILM yeni = new TBLFILM();
            yeni.FilmAdi = f.FilmAdi;
            yeni.Yonetmen = f.Yonetmen;
            yeni.Tur = f.Tur;
            yeni.Sure = f.Sure;
            yeni.YayinTarihi = f.YayinTarihi;
            yeni.afis = f.afis;
           yeni.FragmanLinki = f.FragmanLinki;
            db.TBLFILM.Add(yeni);
            db.SaveChanges();
            return RedirectToAction("Index");


        }
        public ActionResult sil(int id)
        {
            var bul = db.TBLFILM.Find(id);
            db.TBLFILM.Remove(bul);
            db.SaveChanges();
          
            return RedirectToAction("Index");
        }

        public ActionResult Güncelle(TBLFILM f)
        {
            var bul = db.TBLFILM.Find(f.ID);
            bul.FilmAdi = f.FilmAdi;
            bul.Yonetmen = f.Yonetmen;
            bul.Tur = f.Tur;
            bul.Sure = f.Sure;
            bul.YayinTarihi = f.YayinTarihi;
            bul.afis = f.afis;
            bul.FragmanLinki = f.FragmanLinki;
            db.SaveChanges();
      
            return RedirectToAction("Index");
        }
        public ActionResult Dinle(int id)
        {
            var muzik = db.TBLFILM.Find(id);
            return Redirect(muzik.FragmanLinki);
        }
    }
}
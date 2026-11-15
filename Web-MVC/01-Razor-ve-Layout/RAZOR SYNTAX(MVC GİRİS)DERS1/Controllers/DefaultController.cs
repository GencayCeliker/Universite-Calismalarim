using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RAZOR_SYNTAX_MVC_GİRİS_DERS1.Controllers
{
    public class DefaultController : Controller
    {
        // GET: Default
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Sayfa1()
        {
            var meyveler=new List<string>() { "Kerem","Gencay","Baran","Emrah",
                "MUSTAAA","Deniz"};
            ViewBag.liste=meyveler;

            return View();
        }
        public ActionResult Sayfa2()
        {

            return View();
        }
        public ActionResult SelamVer(string ad,string soyad) 
        {
            ViewBag.mesaj="Günaydın "+ ad.ToUpper()+ " "+ soyad.ToUpper() +" iyi çalımalar.";
            return View("Sayfa2");
        }


        public ActionResult Topla(int a,int b)
        {
            int toplam =a + b;
            ViewBag.sonuc=toplam;
            return View("Sayfa2");
        }

        public ActionResult FakBul(int sayi)
        {
            int fak = 1;
                for (int i = 1; i <= sayi; i++)
            {
                fak = fak * i;
            }
                ViewBag.f=fak;
            return View("Sayfa2");

        }
        public ActionResult yaz(int sayi)
        {
            int bul = 0;
            for (int i = 1; i <= sayi; i++)
            {
                bul = bul+ i;
            }
            ViewBag.b = bul;
            return View("Sayfa2");
        }
        public ActionResult Sayfa3()
        {
            return View();
        }


        public ActionResult KareBul(int kk) 
        {
            ViewBag.karealan = kk * kk;
            ViewBag.karecevre=kk * 4;
            return View("Sayfa3");
        }

        public ActionResult cevrebul(int kk)
        {
            ViewBag.karealan = kk * kk;
            ViewBag.karecevre = kk * 4;
            return View("Sayfa3");
        }
        public ActionResult DikBul(int ks,int uk)
        {
            ViewBag.dikalan = ks * uk;
            ViewBag.dikcevre = 2*(ks +uk);
            return View("Sayfa3");
        }
        public ActionResult Bol(int sayi1, int sayi2)
        {
            ViewBag.bolum = sayi1 / sayi2;
           
            return View("Sayfa3");
        }
        public ActionResult Yazım(string mesaj,int sayi)
        {
           string a=" ";
            
            for (int i = 1; i <= sayi; i++)
            {
                a+=mesaj+" "; 
                
                
            }
            ViewBag.yaz = a;
            return View("Sayfa3");
        }
        
        public ActionResult Sayfa4()
        { 
            return View();
        }
        public ActionResult Ornek1(int af,int ko) 
        {
            int satis = af + (af * ko) / 100;
            ViewBag.sf = satis;
            return View("Sayfa4");

        }

        public ActionResult Ornek2(int v,int f)
        {
            string drm;
            double ort = v *0.40+ f*0.60;
            if (ort <60)
            {
                drm = "Üzgünüm Kaldınız";
            }
            else
            {
                drm = "Tebrikler Geçtiniz";
            }
            ViewBag.ort = ort;
            ViewBag.drm= drm;
            return View("Sayfa4");
        }
        public ActionResult Ornek3(int sayi)
        {
            int tplm = 0;
            int crpm = 1;
            for (int i = 1; i <=sayi; i++)
            {
                tplm= tplm+i;
                crpm= crpm*i;
            }
            ViewBag.tplm = tplm;
            ViewBag.crpm = crpm;   
            return View("Sayfa4");
        }
        public ActionResult Ornek4()
        {
            Random a=new Random();
            int[] say=new int[20];
            
            for (int i = 0; i <20; i++)
            {
                say[i]= a.Next(1,51);
            }
            ViewBag.liste = say;
             
            return View("Sayfa4");
        }
        public ActionResult Ornek5()
        {
            var haftaninigünleri = new List<string>() { "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar" };
            ViewBag.gunler=haftaninigünleri; 
            return View("Sayfa4");
        }

        string[] yilinayi = new string[]
        {"Ocak","Şubat","Mart","Nisan","Mayıs","Haziran","Temmuz","Ağustos","Eylül","Ekim","Kasım","Aralık"
        };
        int[] sayilar = new int[11];
        string[] aylar = new string[4];
        int sayi;
        Random r=new Random();
        public ActionResult Ornek6() 
        {
            int sayac = 0;
            while (sayac<4)
            {
                sayi= r.Next(1,12);
                if (Array.IndexOf(sayilar,sayi)==-1)//Sayılar birbirinden farklı oluştuysa
                {

                }
                sayilar[sayac]=sayi;
                aylar[sayac]=yilinayi[sayi];
                sayac++;
            }
            ViewBag.ayliste=aylar;
            return View("Sayfa4");
        }
    }
}
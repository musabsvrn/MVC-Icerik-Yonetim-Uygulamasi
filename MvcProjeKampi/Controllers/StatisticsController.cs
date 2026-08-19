using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DataAccessLayer.Concrete;

namespace MvcProjeKampi.Controllers
{
    public class StatisticsController : Controller
    {
        Context context = new Context();
        // GET: Statistics
        public ActionResult Index()
        {
            var dogrudanSayi = context.Categories.Count();
            ViewBag.KategoriSayisi = dogrudanSayi;
            var toplamBaslik = context.Headings.Count(x => x.Category.CategoryName == "Yazılım");
            ViewBag.BaslikSayisi = toplamBaslik;
            var yazarAdi = context.Writers.Count(x => x.WriterName.Contains("a"));
            ViewBag.yazarSayisi = yazarAdi;
            var enFazla = context.Headings.GroupBy(x=> x.Category.CategoryName).OrderByDescending(z=> z.Count()).Select(y => y.Key).FirstOrDefault();
            ViewBag.EnFazlaBaslik = enFazla;
            var statusTrue = context.Categories.Count(x => x.CategoryStatus == true);
            var statusFalse = context.Categories.Count(y => y.CategoryStatus == false);
            ViewBag.StatusFarki = (statusTrue - statusFalse);
            return View();
        }
    }
}
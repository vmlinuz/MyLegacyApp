using Microsoft.AspNetCore.Mvc;


namespace MyLegacyApp.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Weather Forecast - Modernized (AWS Transform)";

            return View();
        }
    }
}

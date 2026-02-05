using System.Web.Mvc;
using FutsalReservationClient.Filters;

namespace FutsalReservationClient.Controllers
{
    [AuthAttribute]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Username = Session["Username"];
            ViewBag.Role = Session["Role"];
            ViewBag.NamaLengkap = Session["NamaLengkap"];
            return View();
        }

        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}

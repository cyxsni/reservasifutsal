using System;
using System.Threading.Tasks;
using System.Web.Mvc;
using FutsalReservationClient.Models;
using FutsalReservationClient.Services;
using FutsalReservationClient.Helpers;
using FutsalReservationClient.Filters;
namespace FutsalReservationClient.Controllers
{
    [AuthAttribute] 
    [AdminOnly]     
    public class KelolaAdminController : Controller
    {
        public async Task<ActionResult> Index()
        {
            try
            {
                var api = new ApiService();
                string xml = await api.Get("users/admins");
                var data = XmlHelper.DeserializeList<UserModel>(xml);
                return View(data);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal memuat data: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        public ActionResult Tambah()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Tambah(UserModel model)
        {
            try
            {
                var api = new ApiService();

                model.Role = "admin";

                string xmlRequest = XmlHelper.Serialize(model);

                await api.Post("users/admin", xmlRequest);

                TempData["SuccessMessage"] = "Admin baru berhasil ditambahkan!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Gagal menyimpan: " + ex.Message;
                return View(model);
            }
        }

        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                if (Session["IdPelanggan"] != null && Convert.ToInt32(Session["IdPelanggan"]) == id)
                {
                    TempData["ErrorMessage"] = "Anda tidak bisa menghapus akun sendiri!";
                    return RedirectToAction("Index");
                }

                var api = new ApiService();
                await api.Delete($"users/{id}");

                TempData["SuccessMessage"] = "Admin berhasil dihapus.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal hapus: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
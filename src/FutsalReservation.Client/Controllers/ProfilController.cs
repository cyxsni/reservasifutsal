using System;
using System.Threading.Tasks;
using System.Web.Mvc;
using FutsalReservationClient.Models;
using FutsalReservationClient.Services;
using FutsalReservationClient.Helpers; 

namespace FutsalReservationClient.Controllers
{
    public class ProfilController : Controller
    {
        // GET: Profil (Halaman Detail)
        public async Task<ActionResult> Index()
        {
            if (Session["IdPelanggan"] == null) return RedirectToAction("Login", "Auth");

            try
            {
                int id = Convert.ToInt32(Session["IdPelanggan"]);
                var api = new ApiService();

                string xml = await api.Get($"pelanggan/{id}");
                var data = XmlHelper.Deserialize<PelangganModel>(xml);

                return View(data);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal memuat profil: " + ex.Message;
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: Profil/Edit
        public async Task<ActionResult> Edit()
        {
            if (Session["IdPelanggan"] == null) return RedirectToAction("Login", "Auth");

            try
            {
                int id = Convert.ToInt32(Session["IdPelanggan"]);
                var api = new ApiService();
                string xml = await api.Get($"pelanggan/{id}");
                var data = XmlHelper.Deserialize<PelangganModel>(xml);

                return View(data);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: Profil/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(PelangganModel model)
        {
            try
            {
                var api = new ApiService();

                model.IdPelanggan = Convert.ToInt32(Session["IdPelanggan"]);

                string xmlRequest = XmlHelper.Serialize(model);
                await api.Put($"pelanggan/{model.IdPelanggan}", xmlRequest);

                Session["NamaLengkap"] = model.NamaPelanggan;

                TempData["SuccessMessage"] = "Profil berhasil diperbarui!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Gagal update: " + ex.Message;
                return View(model);
            }
        }
    }
}
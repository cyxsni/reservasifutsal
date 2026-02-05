using System.Threading.Tasks;
using System.Web.Mvc;
using FutsalReservationClient.Services;
using FutsalReservationClient.Helpers;
using FutsalReservationClient.Models;
using System.Collections.Generic;
using FutsalReservationClient.Filters;

namespace FutsalReservationClient.Controllers
{
    [AuthAttribute]
    [AdminOnly]
    public class PelangganController : Controller
    {
        // GET: Pelanggan
        public async Task<ActionResult> Index()
        {
            try
            {
                var api = new ApiService();
                string xml = await api.Get("pelanggan");
                List<PelangganModel> data = XmlHelper.DeserializeList<PelangganModel>(xml, "ArrayOfPelangganDTO");
                return View(data);
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal mengambil data: " + ex.Message;
                return View(new List<PelangganModel>());
            }
        }

        // GET: Pelanggan/Tambah
        [AdminOnly]
        public ActionResult Tambah()
        {
            return View(new PelangganModel());
        }

        // POST: Pelanggan/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<ActionResult> Tambah(PelangganModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                if (string.IsNullOrEmpty(model.KodePelanggan))
                {
                    model.KodePelanggan = "P" + System.DateTime.Now.ToString("yyyyMMddHHmmss");
                }

                var api = new ApiService();
                string xmlRequest = XmlHelper.Serialize(model);
                string response = await api.Post("pelanggan", xmlRequest);

                TempData["SuccessMessage"] = "Pelanggan berhasil ditambahkan!";
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                ViewBag.ErrorMessage = "Gagal menambahkan pelanggan: " + ex.Message;
                return View(model);
            }
        }

        // GET: Pelanggan/Edit/5
        [AdminOnly]
        public async Task<ActionResult> Edit(int id)
        {
            try
            {
                var api = new ApiService();
                string xml = await api.Get($"pelanggan/{id}");
                PelangganModel data = XmlHelper.Deserialize<PelangganModel>(xml);
                return View(data);
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal mengambil data: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: Pelanggan/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<ActionResult> Edit(int id, PelangganModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var api = new ApiService();
                string xmlRequest = XmlHelper.Serialize(model);
                string response = await api.Put($"pelanggan/{id}", xmlRequest);

                TempData["SuccessMessage"] = "Pelanggan berhasil diupdate!";
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                ViewBag.ErrorMessage = "Gagal mengupdate pelanggan: " + ex.Message;
                return View(model);
            }
        }

        // GET: Pelanggan/Delete/5
        [AdminOnly]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var api = new ApiService();
                string response = await api.Delete($"pelanggan/{id}");
                TempData["SuccessMessage"] = "Pelanggan berhasil dihapus!";
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal menghapus pelanggan: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        // GET: Pelanggan/Details/5
        public async Task<ActionResult> Details(int id)
        {
            try
            {
                var api = new ApiService();
                string xml = await api.Get($"pelanggan/{id}");
                PelangganModel data = XmlHelper.Deserialize<PelangganModel>(xml);
                return View(data);
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal mengambil data: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
    }
}
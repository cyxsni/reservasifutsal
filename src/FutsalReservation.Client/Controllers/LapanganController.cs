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
    public class LapanganController : Controller
    {
        // GET: Lapangan
        public async Task<ActionResult> Index()
        {
            try
            {
                var api = new ApiService();
                string xml = await api.Get("lapangan");

                System.Diagnostics.Debug.WriteLine("=== RAW XML GET ===");
                System.Diagnostics.Debug.WriteLine(xml);

                List<LapanganModel> data = XmlHelper.DeserializeList<LapanganModel>(xml, "ArrayOfLapanganDTO");
                return View(data);
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal mengambil data: " + ex.Message;
                return View(new List<LapanganModel>());
            }
        }

        // GET: Lapangan/Tambah
        [AdminOnly]
        public ActionResult Tambah()
        {
            return View(new LapanganModel());
        }

        // POST: Lapangan/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<ActionResult> Tambah(LapanganModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var api = new ApiService();
                string xmlRequest = XmlHelper.Serialize(model);
                string response = await api.Post("lapangan", xmlRequest);

                TempData["SuccessMessage"] = "Lapangan berhasil ditambahkan!";
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                ViewBag.ErrorMessage = "Gagal menambahkan lapangan: " + ex.Message;
                return View(model);
            }
        }

        // GET: Lapangan/Edit/5
        [AdminOnly]
        public async Task<ActionResult> Edit(int id)
        {
            try
            {
                var api = new ApiService();

                string xml = await api.Get($"lapangan/{id}");

                
                LapanganModel data = XmlHelper.Deserialize<LapanganModel>(xml);

                if (data == null || data.IdLapangan == 0)
                {
                    TempData["ErrorMessage"] = "Data lapangan tidak ditemukan!";
                    return RedirectToAction("Index");
                }

                return View(data);
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal mengambil data edit: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: Lapangan/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AdminOnly]
        public async Task<ActionResult> Edit(int id, LapanganModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var api = new ApiService();

                string xmlRequest = XmlHelper.Serialize(model);

           
                string response = await api.Put($"lapangan/{id}", xmlRequest);

                TempData["SuccessMessage"] = "Lapangan berhasil diupdate!";
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                ViewBag.ErrorMessage = "Gagal update: " + ex.Message;
                return View(model);
            }
        }

        // GET: Lapangan/Delete/5
        [AdminOnly]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var api = new ApiService();
                string response = await api.Delete($"lapangan/{id}");
                TempData["SuccessMessage"] = "Lapangan berhasil dihapus!";
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal menghapus lapangan: " + ex.Message;
            }
            return RedirectToAction("Index");
        }
    }
}
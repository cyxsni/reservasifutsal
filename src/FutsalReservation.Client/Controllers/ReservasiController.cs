using System;
using System.Threading.Tasks;
using System.Web.Mvc;
using FutsalReservationClient.Services;
using FutsalReservationClient.Helpers;
using FutsalReservationClient.Models;
using System.Collections.Generic;
using FutsalReservationClient.Filters;
using System.Linq;
using System.IO;

namespace FutsalReservationClient.Controllers
{
    [AuthAttribute]
    public class ReservasiController : Controller
    {
        // GET: Reservasi
        public async Task<ActionResult> Index()
        {
            try
            {
                var api = new ApiService();
                string xml = "";
                string role = Session["Role"]?.ToString();
                string idPelanggan = Session["IdPelanggan"]?.ToString();

                if (role == "admin")
                {
                    xml = await api.Get("reservasi");
                }
                else
                {
                    xml = await api.Get($"reservasi/bypelanggan/{idPelanggan}");
                }

                List<ReservasiModel> data = XmlHelper.DeserializeList<ReservasiModel>(xml, "ArrayOfReservasiDTO");

                return View(data);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal mengambil data: " + ex.Message;
                return View(new List<ReservasiModel>());
            }
        }

        // GET: Reservasi/Tambah
        public async Task<ActionResult> Tambah()
        {
            try
            {
                string role = Session["Role"]?.ToString();
                int idPelanggan = Convert.ToInt32(Session["IdPelanggan"]);

                await ReloadDropdowns();

                if (role == "user")
                {
                    return View(new ReservasiModel { IdPelanggan = idPelanggan });
                }

                return View(new ReservasiModel());
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal memuat form: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: Reservasi/Tambah
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Tambah(ReservasiModel model, System.Web.HttpPostedFileBase fileBukti)
        {
            try
            {
                if (Session["Role"]?.ToString() == "user")
                {
                    model.IdPelanggan = Convert.ToInt32(Session["IdPelanggan"]);
                    ModelState.Remove("IdPelanggan");
                }

                if (fileBukti != null && fileBukti.ContentLength > 0)
                {
                    using (var binaryReader = new BinaryReader(fileBukti.InputStream))
                    {
                        byte[] fileData = binaryReader.ReadBytes(fileBukti.ContentLength);
                        model.BuktiPembayaran = Convert.ToBase64String(fileData);
                    }
                }

                if (!ModelState.IsValid)
                {
                    await ReloadDropdowns();
                    return View(model);
                }

                var apiPost = new ApiService();
                string xmlRequest = XmlHelper.Serialize(model);
                string response = await apiPost.Post("reservasi", xmlRequest);

                if (response.Contains("KONFLIK JADWAL"))
                {
                    ViewBag.ErrorMessage = response.Replace("Error: ", "");
                    await ReloadDropdowns();
                    return View(model);
                }

                TempData["SuccessMessage"] = "Reservasi berhasil dibuat!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                string errorMsg = ex.Message;

                if (errorMsg.Contains("KONFLIK JADWAL"))
                {
                    ViewBag.ErrorMessage = errorMsg.Replace("Error: ", "");
                }
                else
                {
                    ViewBag.ErrorMessage = "Gagal membuat reservasi: " + errorMsg;
                }

                await ReloadDropdowns();
                return View(model);
            }
        }

        // GET: Reservasi/Confirm/5
        [AdminOnly]
        public async Task<ActionResult> Confirm(int id)
        {
            try
            {
                var api = new ApiService();
                var updateModel = new ReservasiModel
                {
                    StatusReservasi = "Confirmed",
                    StatusPembayaran = "Lunas",
                };

                string xmlRequest = XmlHelper.Serialize(updateModel);
                await api.Put($"reservasi/updatestatus/{id}", xmlRequest);

                TempData["SuccessMessage"] = "Reservasi berhasil dikonfirmasi!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal konfirmasi: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // GET: Reservasi/Cancel/5
        [AdminOnly]
        public async Task<ActionResult> Cancel(int id)
        {
            try
            {
                var api = new ApiService();
                var updateModel = new ReservasiModel
                {
                    StatusReservasi = "Cancelled",
                };

                string xmlRequest = XmlHelper.Serialize(updateModel);
                await api.Put($"reservasi/updatestatus/{id}", xmlRequest);

                TempData["SuccessMessage"] = "Reservasi berhasil dibatalkan!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal membatalkan: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // GET: Reservasi/Delete/5
        [AdminOnly]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var api = new ApiService();
                await api.Delete($"reservasi/{id}");

                TempData["SuccessMessage"] = "Reservasi berhasil dihapus!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal menghapus: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // GET: Reservasi/Details/5 (Untuk lihat bukti bayar)
        public async Task<ActionResult> Details(int id)
        {
            try
            {
                var api = new ApiService();
                string xml = await api.Get($"reservasi/{id}");
                ReservasiModel data = XmlHelper.Deserialize<ReservasiModel>(xml);

                return View(data);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Gagal mengambil detail: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: Reservasi/Bayar/5
        public async Task<ActionResult> Bayar(int id)
        {
            try
            {
                var api = new ApiService();
                string xml = await api.Get($"reservasi/{id}");
                var data = XmlHelper.Deserialize<ReservasiModel>(xml);

                if (data.StatusPembayaran == "Lunas")
                {
                    TempData["ErrorMessage"] = "Reservasi ini sudah Lunas!";
                    return RedirectToAction("Details", new { id = id });
                }

                return View(data);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: Reservasi/Bayar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Bayar(ReservasiModel model, System.Web.HttpPostedFileBase fileBukti)
        {
            try
            {
                var api = new ApiService();
                string xmlOld = await api.Get($"reservasi/{model.IdReservasi}");
                var dataLama = XmlHelper.Deserialize<ReservasiModel>(xmlOld);

                dataLama.StatusPembayaran = model.StatusPembayaran;
                dataLama.MetodePembayaran = model.MetodePembayaran;

                if (fileBukti != null && fileBukti.ContentLength > 0)
                {
                    using (var binaryReader = new System.IO.BinaryReader(fileBukti.InputStream))
                    {
                        byte[] fileData = binaryReader.ReadBytes(fileBukti.ContentLength);
                        dataLama.BuktiPembayaran = Convert.ToBase64String(fileData);
                    }
                }

                string xmlRequest = XmlHelper.Serialize(dataLama);
                await api.Put($"reservasi/{model.IdReservasi}", xmlRequest);

                TempData["SuccessMessage"] = "Pembayaran berhasil diupdate!";
                return RedirectToAction("Details", new { id = model.IdReservasi });
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Gagal update: " + ex.Message;
                return View(model);
            }
        }

        private async Task ReloadDropdowns()
        {
            var api = new ApiService();
            string role = Session["Role"]?.ToString();

            if (role == "admin")
            {
                try
                {
                    string xmlPelanggan = await api.Get("pelanggan");
                    ViewBag.PelangganList = XmlHelper.DeserializeList<PelangganModel>(xmlPelanggan, "ArrayOfPelangganDTO");
                }
                catch { ViewBag.PelangganList = new List<PelangganModel>(); }
            }

            try
            {
                string xmlLapangan = await api.Get("lapangan");
                var lapanganList = XmlHelper.DeserializeList<LapanganModel>(xmlLapangan, "ArrayOfLapanganDTO");
                ViewBag.LapanganList = lapanganList.Where(l => l.Status == "Tersedia").ToList();
            }
            catch { ViewBag.LapanganList = new List<LapanganModel>(); }
        }
    }
}
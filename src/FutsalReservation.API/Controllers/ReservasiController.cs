using System;
using System.IO;
using System.Linq;
using System.Web.Http;
using System.Xml.Serialization;
using FutsalReservationAPI.Models;

namespace FutsalReservationAPI.Controllers
{
    public class ReservasiController : ApiController
    {
        FutsalDBEntities db = new FutsalDBEntities();

        // GET: api/reservasi 
        [HttpGet]
        public IHttpActionResult Get()
        {
            var rawData = db.reservasi
                .Include("pelanggan")
                .Include("lapangan")
                .OrderByDescending(x => x.tanggal_booking)
                .ToList();

            var result = rawData.Select(r => new ReservasiDTO
            {
                id_reservasi = r.id_reservasi,
                kode_booking = r.kode_booking,
                id_pelanggan = r.id_pelanggan,
                id_lapangan = r.id_lapangan,
                tanggal = r.tanggal,
                jam_mulai = r.jam_mulai,
                jam_selesai = r.jam_selesai,
                durasi = r.durasi,
                total_harga = r.total_harga,
                status_reservasi = r.status_reservasi,
                status_pembayaran = r.status_pembayaran,
                metode_pembayaran = r.metode_pembayaran,
                bukti_pembayaran = r.bukti_pembayaran,
                catatan = r.catatan,
                pelanggan = new PelangganDTO
                {
                    nama_pelanggan = r.pelanggan != null ? r.pelanggan.nama_pelanggan : "Data Terhapus",
                    no_telp = r.pelanggan != null ? r.pelanggan.no_telp : "-"
                },
                lapangan = new LapanganDTO
                {
                    nama_lapangan = r.lapangan != null ? r.lapangan.nama_lapangan : "Data Terhapus",
                    jenis_lapangan = r.lapangan != null ? r.lapangan.jenis_lapangan : "-",
                    harga_per_jam = r.lapangan != null ? r.lapangan.harga_per_jam : 0
                }
            }).ToList();

            return Ok(result);
        }

        // GET: api/reservasi/5 
        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            var r = db.reservasi
                .Include("pelanggan")
                .Include("lapangan")
                .FirstOrDefault(x => x.id_reservasi == id);

            if (r == null) return NotFound();

            var result = new ReservasiDTO
            {
                id_reservasi = r.id_reservasi,
                kode_booking = r.kode_booking,
                id_pelanggan = r.id_pelanggan,
                id_lapangan = r.id_lapangan,
                tanggal = r.tanggal,
                jam_mulai = r.jam_mulai,
                jam_selesai = r.jam_selesai,
                durasi = r.durasi,
                total_harga = r.total_harga,
                status_reservasi = r.status_reservasi,
                status_pembayaran = r.status_pembayaran,
                metode_pembayaran = r.metode_pembayaran,
                catatan = r.catatan,
                bukti_pembayaran = r.bukti_pembayaran,
                pelanggan = new PelangganDTO
                {
                    nama_pelanggan = r.pelanggan != null ? r.pelanggan.nama_pelanggan : "-",
                    no_telp = r.pelanggan != null ? r.pelanggan.no_telp : "-"
                },
                lapangan = new LapanganDTO
                {
                    nama_lapangan = r.lapangan != null ? r.lapangan.nama_lapangan : "-",
                    jenis_lapangan = r.lapangan != null ? r.lapangan.jenis_lapangan : "-",
                    harga_per_jam = r.lapangan != null ? r.lapangan.harga_per_jam : 0
                }
            };

            return Ok(result);
        }

        // GET: api/reservasi/bypelanggan/1 
        [HttpGet]
        [Route("api/reservasi/bypelanggan/{idPelanggan}")]
        public IHttpActionResult GetByPelanggan(int idPelanggan)
        {
            var rawData = db.reservasi
                .Include("pelanggan")
                .Include("lapangan")
                .Where(r => r.id_pelanggan == idPelanggan)
                .OrderByDescending(x => x.tanggal_booking)
                .ToList();

            var result = rawData.Select(r => new ReservasiDTO
            {
                id_reservasi = r.id_reservasi,
                kode_booking = r.kode_booking,
                tanggal = r.tanggal,
                jam_mulai = r.jam_mulai,
                jam_selesai = r.jam_selesai,
                durasi = r.durasi,
                total_harga = r.total_harga,
                status_reservasi = r.status_reservasi,
                status_pembayaran = r.status_pembayaran,
                bukti_pembayaran = r.bukti_pembayaran,
                lapangan = new LapanganDTO
                {
                    nama_lapangan = r.lapangan != null ? r.lapangan.nama_lapangan : "-",
                    jenis_lapangan = r.lapangan != null ? r.lapangan.jenis_lapangan : "-"
                },
                pelanggan = new PelangganDTO
                {
                    nama_pelanggan = r.pelanggan != null ? r.pelanggan.nama_pelanggan : "-"
                }
            }).ToList();

            return Ok(result);
        }

        private bool CekKonflikJadwal(int idLapangan, DateTime tanggal, TimeSpan jamMulai, TimeSpan jamSelesai, int? idReservasiEdit = null)
        {
            var reservasiAktif = db.reservasi
                .Where(r => r.id_lapangan == idLapangan
                    && r.tanggal.Year == tanggal.Year
                    && r.tanggal.Month == tanggal.Month
                    && r.tanggal.Day == tanggal.Day
                    && r.status_reservasi != "Cancelled") 
                .ToList();

            if (idReservasiEdit.HasValue)
            {
                reservasiAktif = reservasiAktif.Where(r => r.id_reservasi != idReservasiEdit.Value).ToList();
            }

            foreach (var r in reservasiAktif)
            {
               
                if ((jamMulai >= r.jam_mulai && jamMulai < r.jam_selesai) ||
                    (jamSelesai > r.jam_mulai && jamSelesai <= r.jam_selesai) ||
                    (jamMulai <= r.jam_mulai && jamSelesai >= r.jam_selesai))
                {
                    return true; 
                }
            }

            return false; 
        }

        // POST: api/reservasi
        [HttpPost]
        public IHttpActionResult Post()
        {
            try
            {
                string xmlBody = Request.Content.ReadAsStringAsync().Result;
                var serializer = new XmlSerializer(typeof(ReservasiDTO));
                ReservasiDTO dto;

                using (var reader = new StringReader(xmlBody))
                {
                    dto = (ReservasiDTO)serializer.Deserialize(reader);
                }

                if (dto == null) return BadRequest("Data NULL");

                int durasiHitung = (int)(dto.jam_selesai - dto.jam_mulai).TotalHours;

                bool adaKonflik = CekKonflikJadwal(dto.id_lapangan, dto.tanggal, dto.jam_mulai, dto.jam_selesai);

                if (adaKonflik)
                {
                    var lapangan = db.lapangan.Find(dto.id_lapangan);
                    string namaLapangan = lapangan != null ? lapangan.nama_lapangan : "Lapangan #" + dto.id_lapangan;

                    return BadRequest($"KONFLIK JADWAL: {namaLapangan} sudah dipesan di tanggal {dto.tanggal:dd/MM/yyyy} pada jam {dto.jam_mulai:hh\\:mm} - {dto.jam_selesai:hh\\:mm}. Silakan pilih waktu lain.");
                }

                string kodeBooking = "BOOK" + DateTime.Now.ToString("yyyyMMddHHmmss");

                var reservasi = new reservasi
                {
                    kode_booking = kodeBooking,
                    id_pelanggan = dto.id_pelanggan,
                    id_lapangan = dto.id_lapangan,
                    tanggal = dto.tanggal,
                    jam_mulai = dto.jam_mulai,
                    jam_selesai = dto.jam_selesai,
                    durasi = durasiHitung > 0 ? durasiHitung : dto.durasi,
                    total_harga = dto.total_harga,
                    status_reservasi = "Pending",
                    status_pembayaran = dto.status_pembayaran,
                    metode_pembayaran = dto.metode_pembayaran,
                    catatan = dto.catatan,
                    tanggal_booking = DateTime.Now,
                    bukti_pembayaran = dto.bukti_pembayaran
                };

                db.reservasi.Add(reservasi);
                db.SaveChanges();

                return Ok("Reservasi berhasil dibuat: " + kodeBooking);
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }

        // PUT: api/reservasi/5
        [HttpPut]
        public IHttpActionResult Put(int id)
        {
            try
            {
                string xmlBody = Request.Content.ReadAsStringAsync().Result;
                var serializer = new XmlSerializer(typeof(ReservasiDTO));
                ReservasiDTO dto;

                using (var reader = new StringReader(xmlBody))
                {
                    dto = (ReservasiDTO)serializer.Deserialize(reader);
                }

                if (dto == null) return BadRequest("Data NULL");

                var data = db.reservasi.Find(id);
                if (data == null) return NotFound();

                bool adaKonflik = CekKonflikJadwal(dto.id_lapangan, dto.tanggal, dto.jam_mulai, dto.jam_selesai, id);

                if (adaKonflik)
                {
                    var lapangan = db.lapangan.Find(dto.id_lapangan);
                    string namaLapangan = lapangan != null ? lapangan.nama_lapangan : "Lapangan #" + dto.id_lapangan;

                    return BadRequest($"KONFLIK JADWAL: {namaLapangan} sudah dipesan di tanggal {dto.tanggal:dd/MM/yyyy} pada jam {dto.jam_mulai:hh\\:mm} - {dto.jam_selesai:hh\\:mm}. Silakan pilih waktu lain.");
                }

                data.tanggal = dto.tanggal;
                data.jam_mulai = dto.jam_mulai;
                data.jam_selesai = dto.jam_selesai;
                data.durasi = dto.durasi;
                data.total_harga = dto.total_harga;
                data.status_reservasi = dto.status_reservasi;
                data.status_pembayaran = dto.status_pembayaran;
                data.metode_pembayaran = dto.metode_pembayaran;
                data.catatan = dto.catatan;

                if (!string.IsNullOrEmpty(dto.bukti_pembayaran))
                {
                    data.bukti_pembayaran = dto.bukti_pembayaran;
                }

                db.SaveChanges();
                return Ok("Reservasi berhasil diupdate");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }

        // PUT: api/reservasi/updatestatus/5
        [HttpPut]
        [Route("api/reservasi/updatestatus/{id}")]
        public IHttpActionResult UpdateStatus(int id)
        {
            try
            {
                string xmlBody = Request.Content.ReadAsStringAsync().Result;
                var serializer = new XmlSerializer(typeof(ReservasiDTO));
                ReservasiDTO dto;

                using (var reader = new StringReader(xmlBody))
                {
                    dto = (ReservasiDTO)serializer.Deserialize(reader);
                }

                if (dto == null) return BadRequest("Data NULL");

                var data = db.reservasi.Find(id);
                if (data == null) return NotFound();

                data.status_reservasi = dto.status_reservasi;
                data.status_pembayaran = dto.status_pembayaran;

                if (dto.status_pembayaran == "Lunas" && data.status_pembayaran != "Lunas")
                {
                    data.tanggal_pembayaran = DateTime.Now;
                }

                db.SaveChanges();
                return Ok("Status berhasil diupdate");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }

        // DELETE: api/reservasi/5
        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var data = db.reservasi.Find(id);
                if (data == null) return NotFound();

                db.reservasi.Remove(data);
                db.SaveChanges();

                return Ok("Reservasi berhasil dihapus");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }
    }
}
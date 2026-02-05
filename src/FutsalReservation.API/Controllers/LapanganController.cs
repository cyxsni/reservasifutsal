using System;
using System.IO;
using System.Linq;
using System.Web.Http;
using System.Xml.Serialization;
using FutsalReservationAPI.Models;

namespace FutsalReservationAPI.Controllers
{
    public class LapanganController : ApiController
    {
        FutsalDBEntities db = new FutsalDBEntities();

        // GET: api/lapangan
        [HttpGet]
        public IHttpActionResult Get()
        {
            var data = db.lapangan.Select(l => new LapanganDTO
            {
                id_lapangan = l.id_lapangan,
                kode_lapangan = l.kode_lapangan,
                nama_lapangan = l.nama_lapangan,
                jenis_lapangan = l.jenis_lapangan,
                harga_per_jam = l.harga_per_jam,
                status = l.status
            }).ToList();

            return Ok(data);
        }

        // GET: api/lapangan/5
        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            var l = db.lapangan.Find(id);
            if (l == null) return NotFound();

            var result = new LapanganDTO
            {
                id_lapangan = l.id_lapangan,
                kode_lapangan = l.kode_lapangan,
                nama_lapangan = l.nama_lapangan,
                jenis_lapangan = l.jenis_lapangan,
                harga_per_jam = l.harga_per_jam,
                status = l.status
            };

            return Ok(result);
        }

        // POST: api/lapangan
        [HttpPost]
        public IHttpActionResult Post()
        {
            try
            {
                string xmlBody = Request.Content.ReadAsStringAsync().Result;

                System.Diagnostics.Debug.WriteLine("=== RAW XML RECEIVED ===");
                System.Diagnostics.Debug.WriteLine(xmlBody);

                var serializer = new XmlSerializer(typeof(LapanganDTO));
                LapanganDTO dto;

                using (var reader = new StringReader(xmlBody))
                {
                    dto = (LapanganDTO)serializer.Deserialize(reader);
                }

                if (dto == null)
                {
                    return BadRequest("Data lapangan tidak valid - DTO is NULL after deserialization");
                }

                if (string.IsNullOrEmpty(dto.kode_lapangan) || string.IsNullOrEmpty(dto.nama_lapangan))
                {
                    return BadRequest("Kode lapangan dan nama lapangan harus diisi");
                }

                var existingLapangan = db.lapangan.FirstOrDefault(l => l.kode_lapangan == dto.kode_lapangan);
                if (existingLapangan != null)
                {
                    return BadRequest("Kode lapangan sudah digunakan");
                }

                var data = new lapangan
                {
                    kode_lapangan = dto.kode_lapangan,
                    nama_lapangan = dto.nama_lapangan,
                    jenis_lapangan = dto.jenis_lapangan,
                    harga_per_jam = dto.harga_per_jam,
                    status = dto.status 
                };

                db.lapangan.Add(data);
                db.SaveChanges();

                return Ok("Lapangan berhasil ditambahkan");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("=== ERROR POST LAPANGAN ===");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return BadRequest("Error: " + ex.Message);
            }
        }
        // PUT: api/lapangan/5
        [HttpPut]
        public IHttpActionResult Put(int id)
        {
            try
            {
                string xmlBody = Request.Content.ReadAsStringAsync().Result;

              
                var serializer = new XmlSerializer(typeof(LapanganDTO));
                LapanganDTO dto;

                using (var reader = new StringReader(xmlBody))
                {
                    dto = (LapanganDTO)serializer.Deserialize(reader);
                }

                if (dto == null)
                {
                    return BadRequest("Data lapangan tidak valid (NULL)");
                }

                var data = db.lapangan.Find(id);
                if (data == null) return NotFound();

                data.kode_lapangan = dto.kode_lapangan;
                data.nama_lapangan = dto.nama_lapangan;
                data.jenis_lapangan = dto.jenis_lapangan;
                data.harga_per_jam = dto.harga_per_jam;
                data.status = dto.status;

                db.SaveChanges();
                return Ok("Lapangan berhasil diupdate");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }

        // DELETE: api/lapangan/5
        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var data = db.lapangan.Find(id);
                if (data == null) return NotFound();

                db.lapangan.Remove(data);
                db.SaveChanges();
                return Ok("Lapangan berhasil dihapus");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }
    }
}
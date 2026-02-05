using System;
using System.IO;
using System.Linq;
using System.Web.Http;
using System.Xml.Serialization;
using FutsalReservationAPI.Models;

namespace FutsalReservationAPI.Controllers
{
    public class PelangganController : ApiController
    {
        FutsalDBEntities db = new FutsalDBEntities();

        // GET: api/pelanggan
        [HttpGet]
        public IHttpActionResult Get()
        {
            var data = db.pelanggan.Select(p => new PelangganDTO
            {
                id_pelanggan = p.id_pelanggan,
                kode_pelanggan = p.kode_pelanggan,
                nama_pelanggan = p.nama_pelanggan,
                no_telp = p.no_telp,
                email = p.email,
                username = p.username,
                role = p.role
            }).ToList();

            return Ok(data);
        }

        // GET: api/pelanggan/5
        [HttpGet]
        public IHttpActionResult Get(int id)
        {
            var p = db.pelanggan.Find(id);
            if (p == null) return NotFound();

            var result = new PelangganDTO
            {
                id_pelanggan = p.id_pelanggan,
                kode_pelanggan = p.kode_pelanggan,
                nama_pelanggan = p.nama_pelanggan,
                no_telp = p.no_telp,
                email = p.email,
                username = p.username,
                role = p.role
            };

            return Ok(result);
        }

        [HttpPost]
        public IHttpActionResult Post() 
        {
            try
            {
                string xmlBody = Request.Content.ReadAsStringAsync().Result;

                var serializer = new XmlSerializer(typeof(PelangganDTO));
                PelangganDTO dto;

                using (var reader = new StringReader(xmlBody))
                {
                    dto = (PelangganDTO)serializer.Deserialize(reader);
                }

                if (dto == null) return BadRequest("Data pelanggan NULL");

                if (db.pelanggan.Any(p => p.username == dto.username))
                {
                    return BadRequest("Username sudah digunakan");
                }

                var data = new pelanggan
                {
                    kode_pelanggan = dto.kode_pelanggan,
                    nama_pelanggan = dto.nama_pelanggan,
                    no_telp = dto.no_telp,
                    email = dto.email,
                    username = dto.username,
                    password = dto.password,
                    role = "user"
                };

                db.pelanggan.Add(data);
                db.SaveChanges();

                return Ok("Pelanggan berhasil ditambahkan");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }

        // PUT: api/pelanggan/5
        [HttpPut]
        public IHttpActionResult Put(int id) 
        {
            try
            {
                string xmlBody = Request.Content.ReadAsStringAsync().Result;

                var serializer = new XmlSerializer(typeof(PelangganDTO));
                PelangganDTO dto;

                using (var reader = new StringReader(xmlBody))
                {
                    dto = (PelangganDTO)serializer.Deserialize(reader);
                }

                if (dto == null) return BadRequest("Data pelanggan NULL");

                var data = db.pelanggan.Find(id);
                if (data == null) return NotFound();

                data.kode_pelanggan = dto.kode_pelanggan;
                data.nama_pelanggan = dto.nama_pelanggan;
                data.no_telp = dto.no_telp;
                data.email = dto.email;
                data.username = dto.username;

                if (!string.IsNullOrEmpty(dto.password))
                {
                    data.password = dto.password;
                }

                db.SaveChanges();
                return Ok("Pelanggan berhasil diupdate");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }

        // DELETE: api/pelanggan/5
        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                var data = db.pelanggan.Find(id);
                if (data == null) return NotFound();

                db.pelanggan.Remove(data);
                db.SaveChanges();

                return Ok("Pelanggan berhasil dihapus");
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }

        // GET: api/pelanggan/admins
        [HttpGet]
        [Route("api/pelanggan/admins")]
        public IHttpActionResult GetAdmins()
        {
            var data = db.pelanggan
                         .Where(p => p.role == "admin") 
                         .Select(p => new PelangganDTO
                         {
                             id_pelanggan = p.id_pelanggan,
                             kode_pelanggan = p.kode_pelanggan,
                             nama_pelanggan = p.nama_pelanggan,
                             username = p.username,
                             no_telp = p.no_telp,
                             role = p.role
                         }).ToList();
            return Ok(data);
        }

        // POST: api/pelanggan/admin 
        [HttpPost]
        [Route("api/pelanggan/admin")]
        public IHttpActionResult PostAdmin()
        {
            try
            {
                string xmlBody = Request.Content.ReadAsStringAsync().Result;
                var serializer = new XmlSerializer(typeof(PelangganDTO));
                PelangganDTO dto;

                using (var reader = new StringReader(xmlBody)) { dto = (PelangganDTO)serializer.Deserialize(reader); }

                if (db.pelanggan.Any(p => p.username == dto.username)) return BadRequest("Username sudah ada");

                var data = new pelanggan
                {
                    kode_pelanggan = "ADM" + DateTime.Now.ToString("yyMMddHHmm"), 
                    nama_pelanggan = dto.nama_pelanggan,
                    username = dto.username,
                    password = dto.password,
                    no_telp = dto.no_telp,
                    role = "admin" 
                };

                db.pelanggan.Add(data);
                db.SaveChanges();
                return Ok("Admin berhasil ditambahkan");
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}
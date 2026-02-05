using System;
using System.Linq;
using System.Web.Http;
using FutsalReservationAPI.Models;

namespace FutsalReservationAPI.Controllers
{
    [RoutePrefix("api/users")]
    public class UsersController : ApiController
    {
        FutsalDBEntities db = new FutsalDBEntities();

        // GET: api/users/admins
        [HttpGet]
        [Route("admins")]
        public IHttpActionResult GetAdmins()
        {
            var data = db.users
                         .Where(u => u.role == "admin")
                         .Select(u => new UserDTO
                         {
                             id_user = u.id_user, 
                             username = u.username,
                             nama_lengkap = u.nama_lengkap,
                             role = u.role
                         }).ToList();
            return Ok(data);
        }

        // POST: api/users/admin
        [HttpPost]
        [Route("admin")]
        public IHttpActionResult PostAdmin(UserDTO dto)
        {
            try
            {
                if (db.users.Any(u => u.username == dto.username))
                    return BadRequest("Username sudah digunakan");

                var newUser = new users
                {
                    username = dto.username,
                    //password = dto.password,
                    nama_lengkap = dto.nama_lengkap,
                    role = "admin"
                };

                db.users.Add(newUser);
                db.SaveChanges();
                return Ok("Admin berhasil ditambahkan");
            }
            catch (Exception ex)
            {
                return BadRequest("Error API: " + ex.Message);
            }
        }

        // DELETE: api/users/5
        [HttpDelete]
        [Route("{id}")]
        public IHttpActionResult Delete(int id)
        {
            var user = db.users.Find(id);
            if (user == null) return NotFound();

            db.users.Remove(user);
            db.SaveChanges();
            return Ok("User dihapus");
        }
    }
}